using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using GalleryManager.Model;

namespace GalleryManager.ViewModel
{
    public class GalleryViewModel : ViewModelBase
    {
        private GalleryModel _galleryModel;
        public ObservableCollection<Artwork> AllArtworks { get; set; }
        public ObservableCollection<Artwork> SelectedArtworks { get; set; }

        public Artwork artwork0 { get { return SelectedArtworks.Count > 0 ? SelectedArtworks[0] : null; } }
        public Artwork artwork1 { get { return SelectedArtworks.Count > 1 ? SelectedArtworks[1] : null; } }
        public Artwork artwork2 { get { return SelectedArtworks.Count > 2 ? SelectedArtworks[2] : null; } }
        public Artwork artwork3 { get { return SelectedArtworks.Count > 3 ? SelectedArtworks[3] : null; } }
        public Artwork artwork4 { get { return SelectedArtworks.Count > 4 ? SelectedArtworks[4] : null; } }
        public Artwork artwork5 { get { return SelectedArtworks.Count > 5 ? SelectedArtworks[5] : null; } }
        public GalleryViewModel(GalleryModel model)
        {
            _galleryModel = model;
            AllArtworks = new ObservableCollection<Artwork>();
            SelectedArtworks = new ObservableCollection<Artwork>();
            UpdateAllArtworks();
        }

        private void UpdateDisplay()
        {
            OnPropertyChanged(nameof(artwork0));
            OnPropertyChanged(nameof(artwork1));
            OnPropertyChanged(nameof(artwork2));
            OnPropertyChanged(nameof(artwork3));
            OnPropertyChanged(nameof(artwork4));
            OnPropertyChanged(nameof(artwork5));
        }

        private void UpdateAllArtworks()
        {
            List<Artwork> artworks = _galleryModel.GetArtworks();
            artworks.ForEach(artwork =>
                {
                    artwork.AddCommand = new RelayCommand(() =>
                    {
                        if (SelectedArtworks.Count >= 6) return;
                        SelectedArtworks.Add(artwork);
                        artwork.Addable = false;
                        artwork.Removable = true;
                        UpdateDisplay();
                    });

                    artwork.RemoveCommand = new RelayCommand(() =>
                    {
                        if (SelectedArtworks.Contains(artwork))
                        {
                            SelectedArtworks.Remove(artwork);
                            artwork.Addable = true;
                            artwork.Removable = false;
                            UpdateDisplay();
                        }
                    });
                    AllArtworks.Add(artwork);
                }
            );

        }
    }
}
