// -----------------------------------------------------------------------------
// Project: ${PROJECT_NAME}
// Copyright (c) 2026
// Author: Evan RIker
// GitHub Account: hutonahill
// Email: evan.k.riker@gmail.com
// 
// License: GNU General Public License
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License version 3 as published by
// the Free Software Foundation.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.
// -----------------------------------------------------------------------------

namespace MyPodThrower.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Data;

public class Episode {
    /// <summary>
    /// The primary key of the episode.
    /// </summary>
    [Key] 
    public uint EpisodeId { get; set; }
    
    /// <summary>
    /// The filepath of the episode.
    /// </summary>
    [Required]
    public string Filepath { get; set; }
    
    /// <summary>
    /// The GUID for the RSS feed.
    /// </summary>
    [Required]
    public string Guid { get; set; } = System.Guid.NewGuid().ToString();
    
    /// <summary>
    /// The time the episode was published. 
    /// </summary>
    [Required]
    public DateTime PublishTime { get; set; }
    
    /// <summary>
    /// The title of the episode.
    /// </summary>
    [Required]
    public string Title { get; set; }
    
    /// <summary>
    /// The description of the episode.
    /// </summary>
    public string? Description { get; set; } = null;
    
    /// <summary>
    /// The filesize of the episode. Generated every time.
    /// </summary>
    [NotMapped]
    public long FileSize {
        get {
            if (string.IsNullOrEmpty(Filepath)) {
                return 0;
            }

            string fullPath = Path.Combine(AppContext.BaseDirectory, "Audio", Filepath);
            
            if (!File.Exists(fullPath)) {
                return 0;
            }

            return new FileInfo(fullPath).Length;
        }
    }
    
    /// <summary>
    /// Generates the feed.
    /// </summary>
    /// <param name="context">The Database context.</param>
    /// <param name="url">The URL of the server.</param>
    /// <returns>The rss feed.</returns>
    public static ContentResult Feed(ThrowerDataContext context, string url) {
        List<Episode> episodes = context.Episodes
           .OrderByDescending(e => e.PublishTime)
           .ToList();
        
        XDocument rss = new (
            new XElement(
                "rss",
                new XAttribute("version", "2.0"),
                new XElement(
                    "channel",
                    new XElement("title", "MyPod Server"),
                    new XElement("link", url),
                    new XElement("description", "My personal audio feed"),
                    episodes.Select(e =>
                        new XElement(
                            "item",
                            new XElement(
                                "title", e.Title
                            ),
                            new XElement("description", e.Description ?? ""),
                            new XElement("guid", e.Guid),
                            new XElement("pubDate", e.PublishTime.ToString("R")),
                            new XElement(
                                "enclosure",
                                new XAttribute("url", $"{url}/audio/{e.Filepath}"),
                                new XAttribute("length", e.FileSize),
                                new XAttribute("type", "audio/mpeg")
                            )
                        )
                    )
                )
            )
        );
        return new ContentResult {
            ContentType = "application/rss+xml",
            Content = rss.ToString()
        };
    }
}