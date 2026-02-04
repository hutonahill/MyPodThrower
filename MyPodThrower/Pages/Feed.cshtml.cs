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

using System.Net;

namespace MyPodThrower.Pages.Feed;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Data;
using Models;

public class Feed : PageModel {
    private readonly ThrowerDataContext _context;
    private readonly IConfiguration _config;
    
    public string RssContent { get; private set; }
    
    public Feed(ThrowerDataContext context, IConfiguration config) {
        _context = context;
        _config = config;
    }
    
    public IActionResult OnGet() {
        string? url = _config["Server:BaseUrl"];
        if (string.IsNullOrEmpty(url)) {
            return new ContentResult {
                Content = "Server base URL is not configured.",
                ContentType = "text/plain",
                StatusCode = 500
            };
        }
        
        ContentResult? rssContent = Episode.Feed(_context, url);
        if (rssContent.Content == null) {
            return new ContentResult {
                Content = "Failed to generate feed.",
                ContentType = "text/plain",
                StatusCode = 500
            };
        }
        
        // Check Accept header
        string accept = HttpContext.Request.Headers["Accept"].ToString();
        
        if (accept.Contains("application/rss+xml") || accept.Contains("application/xml")) {
            // Podcatcher wants XML — return raw feed
            return rssContent;
        }
        
        // Human user — display as raw text in a <pre>
        RssContent = rssContent.Content;
        return Page();
    }
}