using Newtonsoft.Json;

namespace QM.WebDashboard.Models
{
    public class AlertMessage
    {
        public AlertMessage(string title, string text, SweetAlertIcon icon)
        {
                Title = title;
            Text = text;
            Icon = icon.ToString();
        }
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Icon { get; set; } = "info";
    }
    public enum SweetAlertIcon
    {
        success,
        error,
        warning,
        info,
        question
    }



}
