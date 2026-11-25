using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Service;
using SafeDrive.Core.Storage;
using static System.Net.Mime.MediaTypeNames;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class VehiclesController (IVehicleService service,IImageService images) : ControllerBase
    {
        [HttpGet]
        public async Task <ActionResult<PagedResult<VehicleResponse>>>GetAll([FromQuery] int Page = 1, [FromQuery] int PageSize = 10)
        {
            return Ok( await service.GetAll(Page, PageSize));
        }

        [HttpGet("{id:int}")]
        public async Task <ActionResult<VehicleResponse>>GetById(int id)
        {
            return Ok(await service.GetById(id));
        }
        [HttpPost("upload-image")]
       


        public async Task<ActionResult> UploadImage(IFormFile file)
        {
            await using var stream = file.OpenReadStream();
           var url = await images.SaveVehicleImageAsync(stream, file.FileName, file.Length);
          return Ok(new { imageUrl=url });
           
           
        }
        [HttpPost]
        public async Task<ActionResult>Create(CreateVehicleRequest vehicle)
        {
            var created = await service.CreateVehicle(vehicle);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);

        }
       
        [HttpPut]
        [Route("{id:int}")]

        public async Task <ActionResult>Update(int id, UpdateVehicleRequest dto)
        {
            await service.UpdateVehicle(id, dto);
            return NoContent();
        }
        [HttpDelete]
        [Route("{id:int}")]

        public async Task<ActionResult>Delete(int id)
        {
            await service.Delete(id);
            return NoContent();
        }
    }
}
