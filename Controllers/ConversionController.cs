using Microsoft.AspNetCore.Mvc;
using UnitConverterApi.Models;
using UnitConverterApi.Services;

namespace UnitConverterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionController(IConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    [HttpPost]
    public ActionResult<ConversionResponse> Convert(
        ConversionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FromUnit))
        {
            return BadRequest("FromUnit is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ToUnit))
        {
            return BadRequest("ToUnit is required.");
        }

        try
        {
            var result = _conversionService.Convert(
                request.Value,
                request.FromUnit,
                request.ToUnit);

            return Ok(new ConversionResponse
            {
                Value = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                Result = result
            });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}