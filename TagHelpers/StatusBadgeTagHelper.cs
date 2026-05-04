using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FleetApp.TagHelpers
{
    [HtmlTargetElement("status-badge")]
    public class StatusBadgeTagHelper : TagHelper
    {
        public bool WSerwisie { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            
            if (WSerwisie)
            {
                output.Attributes.SetAttribute("class", "badge bg-danger");
                output.Content.SetContent("W Naprawie");
            }
            else
            {
                output.Attributes.SetAttribute("class", "badge bg-success");
                output.Content.SetContent("Dostępny");
            }
        }
    }
}