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

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyPodThrower.Models;

public class PasskeyCredential {
    [Key]
    public string CredentialId { get; set; }
    
    [Required]
    public string Alius { get; set; }
    
    [Required]
    public string PublicKey { get; set; }
    
    [Required]
    public uint Counter { get; set; } = 0;
    
    [Required]
    public Guid UserId { get; set; }
    
    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(User.Passkeys))]
    public User User;
}