using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Models;

public partial class OrderFilterTab : ObservableObject
{
    [ObservableProperty]
    public string name;
    [ObservableProperty]
    public bool isSelected;
    public List<OrderStatus> Filter { get; set; }

    public OrderFilterTab(string name, List<OrderStatus> filter, bool selected = false)
    {
        this.name = name;
        Filter = filter;
        this.isSelected = selected;
    }
}
