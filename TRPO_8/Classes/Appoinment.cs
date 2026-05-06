using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPO_8.Classes
{
   public  class Appoinment : INotifyPropertyChanged
    {
        public DateTime Date { get; set; }
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; } = "";
        public string Recommendations { get; set; } = "";

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
