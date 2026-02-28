using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class ImageRepository : IImageRepository
    {
        private const string FilePath = "../../../Resources/Data/images.csv";

        private readonly Serializer<Image> _serializer;
        private List<Image> _images;

        public ImageRepository()
        {
            _serializer = new Serializer<Image>();
            _images = _serializer.FromCSV(FilePath);
        }

        public List<Image> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Image GetById(int id)
        {
            _images = _serializer.FromCSV(FilePath);
            return _images.FirstOrDefault(im => im.Id == id);
        }

        public List<Image> GetByAccommodationId(int accommodationId)
        {
            _images = _serializer.FromCSV(FilePath);
            return _images.Where(im => im.AccommodationId == accommodationId).ToList();
        }

        public List<Image> Save(List<string> paths, int accommodationId)
        {
            var images = new List<Image>();
            var all = GetAll();
            int nextId = all.Count > 0 ? all.Max(i => i.Id) + 1 : 1;

            using (var writer = new StreamWriter(FilePath, append: true))
            {
                foreach (var path in paths)
                {
                    var img = new Image(nextId++, path, accommodationId);
                    images.Add(img);
                    writer.WriteLine(string.Join("|", img.ToCSV()));
                }
            }

            return images;
        }

        public Image Update(Image image)
        {
            _images = _serializer.FromCSV(FilePath);
            Image current = _images.Find(i => i.Id == image.Id);
            int index = _images.IndexOf(current);
            _images.Remove(current);
            _images.Insert(index, image);
            _serializer.ToCSV(FilePath, _images);
            return image;
        }

        public void Delete(Image image)
        {
            _images = _serializer.FromCSV(FilePath);
            Image found = _images.Find(i => i.Id == image.Id);
            _images.Remove(found);
            _serializer.ToCSV(FilePath, _images);
        }

        public int NextId()
        {
            _images = _serializer.FromCSV(FilePath);
            if (_images.Count < 1)
            {
                return 1;
            }
            return _images.Max(i => i.Id) + 1;
        }
    }
}
