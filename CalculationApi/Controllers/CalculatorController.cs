
using Microsoft.AspNetCore.Mvc;
using CalculationApi.Models; 

namespace CalculationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly AppDbContext _context;


        public CalculatorController(AppDbContext context)
        {
            _context = context;
        }

        public class CalcRequest
        {
            public double A { get; set; }
            public double B { get; set; }
        }


        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CalcRequest request)
        {
            if (request == null)
                return BadRequest("Нет данных");

       
            double result = request.A * request.B;

       
            var calculation = new Calculation
            {
                A = request.A,
                B = request.B,
                Result = result,
                CreatedAt = DateTime.Now
            };

            _context.Calculations.Add(calculation);
            _context.SaveChanges();

            return Ok(new { Result = result });
        }

      
        [HttpGet]
        public List<Calculation> GetAll()
        {
            return _context.Calculations.ToList();
        }

       
        [HttpGet("{id}")]
        public ActionResult<Calculation> GetById(int id)
        {
            var calculation = _context.Calculations.FirstOrDefault(c => c.Id == id);

            if (calculation == null)
            {
                return NotFound($"Запись с ID {id} не найдена");
            }

            return calculation;
        }

      
        [HttpGet("add/{a}/{b}")]
        public double AddFromUrl(double a, double b)
        {
            
            return a * b;
        }

      
        [HttpGet("multiply/{a}/{b}")]
        public double MultiplyFromUrl(double a, double b)
        {
            return a * b;
        }
    }
}