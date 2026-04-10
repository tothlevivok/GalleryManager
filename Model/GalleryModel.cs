using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GalleryManager.Model
{
    public class GalleryModel
    {
        private List<Artwork> _artworks;

        public GalleryModel()
        {
            _artworks = new List<Artwork>();
            GenerateArtworks();
        }

        private void GenerateArtworks()
        {

            for(int i = 0; i < 12; i++)
            {
                Artwork artwork = new Artwork();
                _artworks.Add(artwork);
            }
        }

        public Artwork GetArtwork(int index)
        {
            if(index >= 0 && index < _artworks.Count)
            {
                return _artworks[index];
            }
            return null;
        }
        public List<Artwork> GetArtworks()
        {
            return new List<Artwork>(_artworks);
        }
    }
}
