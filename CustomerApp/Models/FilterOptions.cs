using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Models;

public partial class FilterOptions : ObservableObject
{
    [ObservableProperty]
    public float? lowestPrice;
    [ObservableProperty]
    public float? highestPrice;
    [ObservableProperty]
    public DateTime? orderDate;
}
