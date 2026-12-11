using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FITClothing.Shared.Models;

public class QuoteRequestContext
{
    public string ProductType { get; set; } = "";

    public string SelectedColor { get; set; } = "";

    public string DecorationMethod { get; set; } = "";

    public int Quantity { get; set; }

    public string CategorySlug { get; set; } = "";

    public string UploadedFileName { get; set; } = "";
}
