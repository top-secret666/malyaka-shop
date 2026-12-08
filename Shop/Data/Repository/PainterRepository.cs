using Microsoft.EntityFrameworkCore;
using Shop.Data.interfaces;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data.Repository
{
    public class PainterRepository : IAllPainters
    {
        private readonly AppDBContent appDBContent;
        public PainterRepository(AppDBContent appDBContent)
        {
            this.appDBContent = appDBContent;
        }
        public IEnumerable<Painter> Painters => appDBContent.Painter.Include(c => c.Category);

        public IEnumerable<Painter> getFavPainters => appDBContent.Painter.Where(p => p.isFavourite).Include(c => c.Category);

        public Painter getobjectPainter(int painterId) => appDBContent.Painter.FirstOrDefault(p => p.id == painterId);

    }
}
