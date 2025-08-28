using Microsoft.AspNetCore.Mvc;
using MVC_TAGHELPERS.Models;

namespace MVC_TAGHELPERS.Controllers
{
    public class MatrixController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new MatrixViewModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(MatrixViewModel model)
        {
            if (model.MatrixA == null || model.MatrixB == null)
                return View(model);

            var size = model.Size;
            var result = new List<List<int>>();

            for (int i = 0; i < size; i++)
            {
                result.Add(new List<int>());
                for (int j = 0; j < size; j++)
                {
                    if (model.Operation == "Add")
                        result[i].Add(model.MatrixA[i][j] + model.MatrixB[i][j]);
                    else if (model.Operation == "Multiply")
                    {
                        int sum = 0;
                        for (int k = 0; k < size; k++)
                            sum += model.MatrixA[i][k] * model.MatrixB[k][j];
                        result[i].Add(sum);
                    }
                }
            }

            model.Result = result;
            return View(model);
        }
    }
}
