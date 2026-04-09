using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace LOGIN
{
    [DataContract]
    [Serializable]
    public class Food : IEquatable<Food>, ICloneable, INotifyPropertyChanged
    {
        private string _name;
        private decimal _price;
        private string _category;

        public event PropertyChangedEventHandler PropertyChanged;

        public Food() : this("Unknown", 0m, "Khác") { }

        public Food(string name, decimal price, string category = "Khác")
        {
            Name = name;
            Price = price;
            Category = category;
        }

        [DataMember]
        public string Name
        {
            get => _name;
            set
            {
                var v = (value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(v))
                    throw new ArgumentException("Tên món không được rỗng.", nameof(Name));
                if (_name == v) return;
                _name = v;
                OnPropertyChanged(nameof(Name));
            }
        }

        [DataMember]
        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0m) throw new ArgumentOutOfRangeException(nameof(Price), "Giá phải >= 0.");
                if (_price == value) return;
                _price = value;
                OnPropertyChanged(nameof(Price));
            }
        }

        [DataMember]
        public string Category
        {
            get => _category;
            set
            {
                var v = string.IsNullOrWhiteSpace(value) ? "Khác" : value.Trim();
                if (_category == v) return;
                _category = v;
                OnPropertyChanged(nameof(Category));
            }
        }

        protected void OnPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public object Clone() => new Food(Name, Price, Category);

        public override string ToString() => $"{Name} - {Price:N0}đ ({Category})";

        public bool Equals(Food other)
        {
            if (ReferenceEquals(other, null)) return false;
            if (ReferenceEquals(this, other)) return true;
            return string.Equals(Name, other.Name, StringComparison.Ordinal)
                && string.Equals(Category, other.Category, StringComparison.Ordinal)
                && Price == other.Price;
        }

        public override bool Equals(object obj) => Equals(obj as Food);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Name?.GetHashCode() ?? 0);
                hash = hash * 23 + (Category?.GetHashCode() ?? 0);
                hash = hash * 23 + Price.GetHashCode();
                return hash;
            }
        }
    }
}