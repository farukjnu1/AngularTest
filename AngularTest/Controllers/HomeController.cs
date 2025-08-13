using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AngularTest.Models;

namespace AngularTest.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Departments()
        {
            ViewData["Message"] = "Your contact page.";
            
            return View();
        }

        #region dept data
        HRContext ctx = new HRContext();

        [HttpGet]
        [Route("deptgetall")]
        public IQueryable<Dept> GetDept()
        {
            try
            {
                return ctx.Dept;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("deptgetbyid/{id}")]
        public Dept GetByDeptId(int id)
        {
            Dept obj = new Dept();
            try
            {
                obj = ctx.Dept.Find(id);
                return obj;
            }
            catch (Exception)
            {
                throw;
            }

            
        }

        [HttpPost]
        [Route("deptinsert")]
        public IActionResult PostDept([FromBody]Dept obj)
        {
            object resdata = null; bool resstate = false;
            if (!ModelState.IsValid)
            {
                resstate = false;
            }
            try
            {
                ctx.Dept.Add(obj);
                ctx.SaveChanges();
                resstate = true;
                resdata = new { resstate, obj };
                return Ok(resdata);
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        [HttpPut]
        [Route("deptupdate")]
        public IActionResult PutDept([FromBody]Dept obj)
        {
            object resdata = null; bool resstate = false;
            if (!ModelState.IsValid)
            {
                resstate = false;
            }

            try
            {
                Dept dept = new Dept();
                dept = ctx.Dept.Find(obj.DeptId);
                if (dept != null)
                {
                    dept.DeptName = obj.DeptName;
                    ctx.SaveChanges();
                    resstate = true;
                    resdata = new { resstate, obj };
                }
                return Ok(resdata);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpDelete]
        [Route("deptdelete/{id}")]
        public IActionResult DeleteDept(int id)
        {
            object resdata = null; bool resstate = false;
            Dept obj = ctx.Dept.Find(id);
            if (obj == null)
            {
                return NotFound();
            }
            try
            {
                ctx.Dept.Remove(obj);
                ctx.SaveChanges();
                resstate = true;
                resdata = new { resstate, obj };
                return Ok(resdata);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
