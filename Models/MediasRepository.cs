using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.UI.WebControls;

namespace Models
{
    public class MediasRepository : Repository<Media>
    {
        public List<string> MediasCategories()
        {
            List<string> Categories = new List<string>();
            foreach (Media media in ToList().OrderBy(m => m.Category))
            {
                if (Categories.IndexOf(media.Category) == -1)
                {
                    Categories.Add(media.Category);
                }
            }
            return Categories;
        }

        public void DeleteByOwnerId(int ownerId)
        {
            List<Media> medias = ToList().Where(m => m.OwnerId == ownerId).ToList();
            foreach (Media media in medias)
            {
                Delete(media.Id);
            }
        }
    }
}