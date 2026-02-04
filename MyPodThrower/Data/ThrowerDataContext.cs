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

using Microsoft.EntityFrameworkCore;
using MyPodThrower.Models;

namespace MyPodThrower.Data;

public class ThrowerDataContext : DbContext {

    /// <summary>
    /// Initializes a new instance of the <see cref="ThrowerDataContext"/> class.
    /// </summary>
    /// <param name="options">options for the database.</param>
    public ThrowerDataContext(DbContextOptions<ThrowerDataContext> options)
        : base(options) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ThrowerDataContext"/> class.
    /// </summary>
    public ThrowerDataContext() : base(new DbContextOptions<ThrowerDataContext>()) { }
    
    /// <summary>
    /// The episodes we are providing.
    /// </summary>
    public DbSet<Episode> Episodes { get; set; } = null!;
    
    /// <summary>
    /// The users. 
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;
    
    /// <summary>
    /// The passkeys users have.
    /// </summary>
    public DbSet<PasskeyCredential> Passkeys { get; set; } = null!;
    
    /// <summary>
    /// Code that gets run on set up.
    /// </summary>
    /// <param name="optionsBuilder">options for the database.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        if (!optionsBuilder.IsConfigured) {
            // Use a relative SQLite file in the project folder
            optionsBuilder.UseSqlite("Data Source=thrower.db");
        }
    }
}