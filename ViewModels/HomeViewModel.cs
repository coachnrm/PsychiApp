using PsychiApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PsychiApp.ViewModels
{
    public class HomeViewModel
    {
        public ObservableCollection<ArticleItem> Articles { get; } = new()
        {
            new ArticleItem
            {
                Title = "The 25 Healthiest Fruits You Can Eat, According to a Nutritionist",
                Meta  = "Jun 10, 2021 • 5min read",
                Thumbnail = "thumb.png"
            },
            new ArticleItem
            {
                Title = "The 25 Healthiest Fruits You Can Eat, According to a Nutritionist",
                Meta  = "Jun 10, 2021 • 5min read",
                Thumbnail = "thumb.png"
            },
            new ArticleItem
            {
                Title = "The 25 Healthiest Fruits You Can Eat, According to a Nutritionist",
                Meta  = "Jun 10, 2021 • 5min read",
                Thumbnail = "thumb.png"
            }
        };
    }
}
