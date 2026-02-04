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
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyPodThrower.Data;

namespace MyPodThrower.Pages;

[IgnoreAntiforgeryToken]
public class Debug : PageModel {
    private readonly ThrowerDataContext _context;
    
    public Debug(ThrowerDataContext context) {
        _context = context;
    }
    
    public void OnGet() { }
    
    public IActionResult OnPost()
    {
#if DEBUG
        _context.Passkeys.RemoveRange(_context.Passkeys);
        _context.Users.RemoveRange(_context.Users);
        _context.Episodes.RemoveRange(_context.Episodes);
        _context.SaveChanges();
        
        return new OkResult();
#else
            return new StatusCodeResult((int)HttpStatusCode.Forbidden); // forbid in production
#endif
    }
}