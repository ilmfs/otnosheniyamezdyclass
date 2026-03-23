using System;

namespace z4
{
    interface IImageFilter
    {
        void ApplyFilter(string filterName);
    }
    interface IVideoFilter
    {
        void ApplyFilter(string filterName);
    }
    class MediaProcessor : IImageFilter, IVideoFilter
    {        void IImageFilter.ApplyFilter(string filterName)
        {
            Console.WriteLine($"применён фильтр к изображению: {filterName}");
        }
        void IVideoFilter.ApplyFilter(string filterName)
        {
            Console.WriteLine($"применён фильтр к видео: {filterName}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MediaProcessor processor = new MediaProcessor();
            IImageFilter imageFilter = processor;
            IVideoFilter videoFilter = processor;
            imageFilter.ApplyFilter("Black&White");
            videoFilter.ApplyFilter("Cinematic");
            Console.ReadLine();
        }
    }
}
