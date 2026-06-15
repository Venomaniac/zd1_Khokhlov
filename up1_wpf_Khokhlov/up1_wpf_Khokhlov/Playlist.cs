using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up1_wpf_Khokhlov
{
    internal class Playlist
    {
        private List<Song> list;
        private int currentIndex;

        public Playlist()
        {
            list = new List<Song>();
            currentIndex = 0;
        }
        public Song CurrentSong()
        {
            if (list.Count > 0)
                return list[currentIndex];
            else
                throw new InvalidOperationException("Невозможно получить текущую аудиозапись для пустого плейлиста!");
        }
        public int Count => list.Count;
        public int CurrentIndex => currentIndex;
        public List<Song> GetAllSongs() => list.ToList();
        public void AddSong(Song song)
        {
            list.Add(song);
        }
        public void AddSong(string author, string title, string filename)
        {
            list.Add(new Song(author, title, filename));
        }
        public bool Next()
        {
            if (list.Count == 0) return false;

            if (currentIndex < list.Count - 1)
            {
                currentIndex++;
                return true;
            }
            else
            {
                currentIndex = 0;
                return true;
            }
        }
        public bool Previous()
        {
            if (list.Count == 0) return false;

            if (currentIndex > 0)
            {
                currentIndex--;
                return true;
            }
            else
            {
                currentIndex = list.Count - 1;
                return true;
            }
        }
        public bool GoToIndex(int index)
        {
            if (index >= 0 && index < list.Count)
            {
                currentIndex = index;
                return true;
            }
            return false;
        }
        public void GoToStart()
        {
            if (list.Count > 0)
                currentIndex = 0;
        }
        public bool RemoveAt(int index)
        {
            if (index >= 0 && index < list.Count)
            {
                list.RemoveAt(index);
                if (list.Count == 0)
                {
                    currentIndex = 0;
                }
                else if (currentIndex >= list.Count)
                {
                    currentIndex = list.Count - 1;
                }
                else if (index < currentIndex)
                {
                    currentIndex--;
                }
                return true;
            }
            return false;
        }
        public bool RemoveSong(Song song)
        {
            int index = list.FindIndex(s => s.Author == song.Author && s.Title == song.Title && s.Filename == song.Filename);
            if (index != -1)
            {
                return RemoveAt(index);
            }
            return false;
        }
        public void Clear()
        {
            list.Clear();
            currentIndex = 0;
        }
    }
}
