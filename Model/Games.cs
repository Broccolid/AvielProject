using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Games : BaseEntity
    {
        private Levels levelsId;
        private DateTime dateOfPlay;
        private int whoOpened;
        public Levels LevelsId { get => levelsId; set => levelsId = value; }
        public DateTime DateOfPlay { get => dateOfPlay; set => dateOfPlay = value; }
        public int WhoOpened { get => whoOpened; set => whoOpened = value; }
    }
}
