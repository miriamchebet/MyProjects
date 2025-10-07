using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EMS.Data.Extensions
{
    public static class ControllerExtensions
    {
        public static void SetAlert(this Controller controller, string title, AlertType type = AlertType.Danger, string? icon = null)
        {
            controller.ViewData["AlertTitle"] = title;
            controller.ViewData["AlertType"] = type.ToString().ToLower();

            controller.ViewData["AlertIcon"] = icon ?? type switch
            {
                AlertType.Success => "check",
                AlertType.Info => "info-circle",
                AlertType.Warning => "exclamation-circle",
                AlertType.Danger => "exclamation-triangle",
                _ => "info-circle"
            };
        }
    }
}
