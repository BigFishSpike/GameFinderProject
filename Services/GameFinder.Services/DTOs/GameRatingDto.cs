using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GameFinder.Services.DTOs
{
    public class GameRatingDto : GameDto
    {
        [Range(1, 5)]
        public int Rating { get; set; }
    }
}
