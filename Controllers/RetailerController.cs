using BajajElectricals.DTO;
using BajajElectricals.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;
using System.Text.Json.Serialization;

[ApiController]
[Route("api/[controller]")]
public class RetailerController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RetailerController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File not selected");

        var retailers = new List<Retailer>();

        using (var stream = new MemoryStream())
        {
            await file.CopyToAsync(stream);

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage(stream))
            {
                var sheet = package.Workbook.Worksheets[0];
                int rowCount = sheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    var shopName = sheet.Cells[row, 1].Text;

                    if (string.IsNullOrWhiteSpace(shopName))
                        continue;

                    var retailer = new Retailer
                    {
                        RetailerName = shopName,
                        City = sheet.Cells[row, 2].Text,
                        Zone = sheet.Cells[row, 3].Text,
                        State = sheet.Cells[row, 4].Text,
                        Pincode = sheet.Cells[row, 5].Text,
                        IndustryCategory = sheet.Cells[row, 6].Text,
                        SubmittedBy = sheet.Cells[row, 7].Text,
                        CreatedAt = DateTime.Now
                    };

                    retailers.Add(retailer);
                }
            }
        }

        await _context.Retailers.AddRangeAsync(retailers);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Data uploaded successfully",
            count = retailers.Count
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rawData = await (
                      from r in _context.Retailers
                      join e in _context.RetailerEvaluations
                          on r.Id equals e.RetailerId into evalGroup
                      from e in evalGroup
                          .OrderByDescending(x => x.Id)
                          .Take(1)
                          .DefaultIfEmpty()

                      orderby r.Id descending

                      select new
                      {
                          r,
                          e
                      }
                  ).ToListAsync();
        var data = rawData.Select(x => new RetailerListDto
        {
            Id = x.r.Id,
            RetailerName = x.r.RetailerName,
            City = x.r.City,
            Zone = x.r.Zone,
            State = x.r.State,
            CreatedAt = x.r.CreatedAt,
            SubmittedBy = x.r.SubmittedBy,

            FmrScore = x.e?.FmrScore ?? 0,
            FmrBand = x.e?.FmrBand,
            FinalEnvironmentCluster = x.e?.FinalEnvironmentCluster,
            BajajPotential = x.e?.BajajPotential ?? 0,
            OpportunityType = x.e?.OpportunityType,

            // ✅ SAFE split (in-memory)
            EnvironmentFamily = x.e?.FinalEnvironmentCluster != null
                ? x.e.FinalEnvironmentCluster.Split(" | ")[0]
                : null,

            FormatArchetype = x.e?.FinalEnvironmentCluster != null
                ? x.e.FinalEnvironmentCluster.Split(" | ").ElementAtOrDefault(1)
                : null,

            EngagementMode = x.e?.FinalEnvironmentCluster != null
                ? x.e.FinalEnvironmentCluster.Split(" | ").ElementAtOrDefault(2)
                : null,
            PrimaryOrientation=x.e?.PrimaryOrientation,
            SecondaryOrientation = x.e?.SecondaryOrientation,
            StoreFormat = x.e?.StoreFormat,
            DisplayStructure = x.e?.DisplayStructure,
            CustomerType = x.e?.CustomerType,
            SellingBehavior = x.e?.SellingBehavior,
            StoreSizeBand = x.e?.StoreSizeBand,
            BrandPresence = x.e?.BrandPresence,
            CategoryDepth = x.e?.CategoryDepth,
            CatchmentPower = x.e?.CatchmentPower,
            BajajPotentialTier = x.e?.BajajPotentialTier,
            BajajOverallPotential = x.e?.BajajPotential,
        }).ToList();

        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRetailerById(int id)
    {
        var data = await (
            from r in _context.Retailers
            join e in _context.RetailerEvaluations
                on r.Id equals e.RetailerId into evalGroup
            from e in evalGroup
                .OrderByDescending(x => x.UpdatedAt)
                .Take(1) 
                .DefaultIfEmpty()
            where r.Id == id
            select new RetailerDetailsDto
            {
                Id = r.Id,
                RetailerName = r.RetailerName,
                City = r.City,
                Zone = r.Zone,
                State = r.State,
                IndustryCategory = r.IndustryCategory,
                SubmittedBy = r.SubmittedBy,
                PrimaryOrientation = e != null ? e.PrimaryOrientation : null,
                SecondaryOrientation = e != null ? e.SecondaryOrientation : null,
                StoreFormat = e != null ? e.StoreFormat : null,
                DisplayStructure = e != null ? e.DisplayStructure : null,
                CustomerType = e != null ? e.CustomerType : null,
                SellingBehavior = e != null ? e.SellingBehavior : null,
                StoreSizeBand = e != null ? e.StoreSizeBand : null,
                BrandPresence = e != null ? e.BrandPresence : null,
                CategoryDepth = e != null ? e.CategoryDepth : null,
                CatchmentPower = e != null ? e.CatchmentPower : null,

                FmrData = e != null ? e.FmrData : null,

                FinalEnvironmentCluster = e != null ? e.FinalEnvironmentCluster : null,
                BajajPotential = e != null ? e.BajajPotential : null,
                BajajPotentialTier = e != null ? e.BajajPotentialTier : null,

                FmrScore = e != null ? e.FmrScore : null,
                FmrBand = e != null ? e.FmrBand : null,
                OpportunityType = e != null ? e.OpportunityType : null,

                UpdatedAt = e != null ? e.UpdatedAt : null
            }
        ).FirstOrDefaultAsync();

        if (data == null)
            return NotFound();

        return Ok(data);
    }

    [HttpPost("save")]
    public async Task<IActionResult> SaveRetailer([FromBody] RetailerFormDto dto)
    {
        var retailer = await _context.Retailers.FindAsync(dto.Id);

        if (retailer == null)
            return NotFound();

        retailer.RetailerName = dto.RetailerName;
        retailer.City = dto.City;
        retailer.Zone = dto.Zone;
        retailer.State = dto.State;
        retailer.IndustryCategory = dto.IndustryCategory;
        retailer.SubmittedBy = dto.SubmittedBy;
        retailer.UpdatedAt = DateTime.Now;

        var eval = await _context.RetailerEvaluations.FirstOrDefaultAsync(x => x.RetailerId == dto.Id);

        if (eval == null)
        {
            eval = new RetailerEvaluation
            {
                RetailerId = dto.Id,
                UpdatedAt = DateTime.Now
            };

            _context.RetailerEvaluations.Add(eval);
        }
        else
        {
            eval.UpdatedAt = DateTime.Now;
        }

        eval.PrimaryOrientation = dto.PrimaryOrientation;
        eval.SecondaryOrientation = dto.SecondaryOrientation;
        eval.StoreFormat = dto.StoreFormat;
        eval.DisplayStructure = dto.DisplayStructure;
        eval.CustomerType = dto.CustomerType;
        eval.SellingBehavior = dto.SellingBehavior;
        eval.StoreSizeBand = dto.StoreSizeBand;
        eval.BrandPresence = dto.BrandPresence;
        eval.CategoryDepth = dto.CategoryDepth;
        eval.CatchmentPower = dto.CatchmentPower;
        eval.FmrData = dto.FmrData != null ? JsonConvert.SerializeObject(dto.FmrData): null;
        eval.UpdatedAt = DateTime.Now;

        eval.FinalEnvironmentCluster = dto.FinalEnvironmentCluster;
        eval.BajajPotential = dto.BajajPotential;
        eval.BajajPotentialTier = dto.BajajPotentialTier;

        eval.FmrScore = dto.FmrScore;
        eval.FmrBand = dto.FmrBand;
        eval.OpportunityType = dto.OpportunityType;

        await _context.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchRetailers(string? search)
    {
        var dataQuery =
            from r in _context.Retailers
            join e in _context.RetailerEvaluations
                on r.Id equals e.RetailerId into evalGroup
            from e in evalGroup.DefaultIfEmpty()
            select new RetailerSearchDto
            {
                Id = r.Id,
                RetailerName = r.RetailerName,
                City = r.City,
                Zone = r.Zone,
                State = r.State,
                SubmittedBy = r.SubmittedBy,
                CreatedAt = r.CreatedAt,

                FmrScore = e.FmrScore,
                FmrBand = e.FmrBand,
                FinalEnvironmentCluster = e.FinalEnvironmentCluster,
                BajajPotential = e.BajajPotential,
                OpportunityType = e.OpportunityType
            };

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();

            dataQuery = dataQuery.Where(x =>
                x.RetailerName.ToLower().Contains(search) ||
                x.City.ToLower().Contains(search) ||
                x.Zone.ToLower().Contains(search) ||
                x.State.ToLower().Contains(search) ||
                x.SubmittedBy.ToLower().Contains(search) ||
                x.FmrBand.ToLower().Contains(search) ||
                x.OpportunityType.ToLower().Contains(search) ||
                x.FinalEnvironmentCluster.ToLower().Contains(search)
            );
        }

        var result = await dataQuery.ToListAsync();

        return Ok(result);
    }
}