using System.Web;
using System.Web.Optimization;

namespace UTOTraGop
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            // TẠNG THỜI TẮT TẤT CẢ BUNDLES - APP SẼ SỬ DỤNG DIRECT SCRIPT TAGS TRONG _LAYOUT.CSHTML
            BundleTable.EnableOptimizations = false;

            // TẤT CẢ BUNDLES ĐÃ BỊ TẮT - SỬ DỤNG DIRECT PATHS TRONG VIEWS
            
            // jQuery Bundle - COMMENTED OUT
            // bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            //           "~/Content/js/jquery-3.7.0.min.js"));

            // jQuery Validation Bundle - COMMENTED OUT  
            // bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
            //           "~/Content/js/jquery.validate.min.js",
            //           "~/Content/js/jquery.validate.unobtrusive.min.js"));

            // Modernizr Bundle - COMMENTED OUT
            // bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
            //           "~/Content/js/modernizr-*.js"));

            // Bootstrap Bundle - COMMENTED OUT  
            // bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
            //           "~/Content/js/bootstrap.bundle.min.js"));

            // CSS Bundle - COMMENTED OUT
            // bundles.Add(new StyleBundle("~/Content/css").Include(
            //           "~/Content/css/bootstrap.min.css",
            //           "~/Content/css/Site.css"));
        }
    }
}
