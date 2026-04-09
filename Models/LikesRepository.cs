using DAL;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class LikesRepository : Repository<Like>
    {


        public void DeleteByUserId(int userId)
        {
            List<Like> likes = ToList().Where(l => l.UserId == userId).ToList();
            foreach (Like like in likes)
            {
                Delete(like.Id);
            }
        }

        public void DeleteByMediaId(int mediaId)
            {
                List<Like> likes = ToList().Where(l => l.MediaId == mediaId).ToList();
                foreach (Like like in likes)
                {
                    Delete(like.Id);
                }
        }
    }
}