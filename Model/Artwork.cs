using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Accessibility;
using CommunityToolkit.Mvvm.Input;
using GalleryManager.ViewModel;

namespace GalleryManager.Model
{
    public class Artwork : ViewModelBase
    {
        public enum ArtworkType
        {
            Painting,
            Sculpture
        }
        protected static Random random = new Random();
        private List<string> artworkAdjectives = new List<string>(){ "Colorful", "Bright", "Dark", "Soft", "Bold", "Calm", "Warm", "Cool", "Simple", "Detailed" };
        private List<string> artworkSubjects = new List<string>(){"Landscape", "Portrait", "Still Life", "Seascape", "Cityscape", "Forest Scene", "Mountain View", "Flower Garden", "Sunset Sky", "Abstract Shapes"};

        private string _name {  get; set; }
        private ArtworkType _type {  get; set; }
        private int _price {  get; set; }
        private string _image {  get; set; }
        private bool _addable {  get; set; }
        private bool _removable {  get; set; }

        public string Name { get { return _name; } }
        public ArtworkType Type { get { return _type; } }
        public int Price { get { return _price; } }
        public string Image { get { return _image; } }
        public bool Addable
        {
            get { return _addable; }
            set
            {
                if (value != _addable)
                {
                    _addable = value;
                    OnPropertyChanged(nameof(Addable));
                }
            }
        }

        public bool Removable
        {
            get { return _removable; }
            set
            {
                if (value != _removable)
                {
                    _removable = value;
                    OnPropertyChanged(nameof(Removable));
                }
            }
        }

        public RelayCommand AddCommand { get; set; }
        public RelayCommand RemoveCommand { get; set; }

        public Artwork()
        {
            _name = artworkAdjectives[random.Next(0, artworkAdjectives.Count)] + " " + artworkSubjects[random.Next(0, artworkSubjects.Count)];
            _type = random.Next(0,2) == 0 ? ArtworkType.Painting : ArtworkType.Sculpture;
            _price = random.Next(100, 2001);
            _image = $"assets/artwork{random.Next(0,30)}.png";

            _addable = true;
            _removable = false;
        }
    }
}
