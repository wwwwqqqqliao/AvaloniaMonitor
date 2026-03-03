using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AvaloniaApplication1.Models
{
    public class MonitorModel : INotifyPropertyChanged
    {
        

        public string  ItemHeader    { get; set; }


        private int _value;
        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
            }
        }

       

        public string Unit{ get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
