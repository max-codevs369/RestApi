using LatihanApi2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LatihanApi2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BiodataController : ControllerBase
    {
        private static List<Biodata> biodatas = new List<Biodata>()
        {
            new Biodata {Id = 1,Nama = "Mahdi", Tanggal_lahir = "14 april 2000", Alamat = "Lintau"},
            new Biodata {Id = 2,Nama = "Jokar", Tanggal_lahir = "14 april 2000", Alamat = "Lintau"}
        };

        [HttpGet]
        public IEnumerable<Biodata> Get()
        {
            return biodatas;
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var index = biodatas.FindIndex(i => i.Id == id);
            if(index != -1)
            {
                return Ok(biodatas[index]);
            }
            return NotFound();
        }

        [HttpPost]
        public void Post([FromBody] Biodata biodata)
        {
            biodatas.Add(biodata);
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Biodata biodata)
        {
            var index = biodatas.FindIndex(i  => i.Id == id);
            if (index != -1)
            {
                biodatas[index] = biodata;
                return NoContent();
            }
            return NotFound();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var index = biodatas.FindIndex(i => i.Id == id);
            if (index != -1)
            {
                biodatas.RemoveAt(index);
                return NoContent();
            }
            return NotFound();
        }
    }
}
