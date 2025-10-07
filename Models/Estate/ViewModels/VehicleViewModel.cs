
using System.Collections.Generic;
using EMS.Models.Estate;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EMS.Models.Estate.ViewModels
{
    public class VehicleViewModel
    {
        public Vehicle Vehicle { get; set; } = new Vehicle();

        public IEnumerable<SelectListItem> Makes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Models { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Colors { get; set; } = new List<SelectListItem>();
    }
}
