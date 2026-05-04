using Microsoft.AspNetCore.Razor.TagHelpers;
using System;

namespace FleetApp.TagHelpers
{
    [HtmlTargetElement("stopka-autorska")]
    public class StopkaTagHelper : TagHelper
    {
        public string AppName { get; set; } = "FleetApp";

        public string? SupportEmail { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "footer";

            output.Attributes.SetAttribute("class", "border-top footer text-muted text-center pt-3 mt-5 pb-3");

            var currentYear = DateTime.Now.Year;

            var htmlContent = $@"
                <div class='container'>
                    <span>&copy; {currentYear} - <strong>{AppName}</strong>. Wszelkie prawa zastrzeżone.</span>
            ";

            if (!string.IsNullOrEmpty(SupportEmail))
            {
                htmlContent += $@"
                    <span class='d-block mt-1 small'>
                        Potrzebujesz pomocy? Napisz: <a href='mailto:{SupportEmail}'>{SupportEmail}</a>
                    </span>";
            }

            htmlContent += "</div>";

            output.Content.SetHtmlContent(htmlContent);
        }
    }
}