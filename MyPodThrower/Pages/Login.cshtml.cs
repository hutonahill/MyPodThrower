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

using System.Diagnostics;
using MyPodThrower.Data;
using MyPodThrower.Models;
using Passwordless.Models;

namespace MyPodThrower.Pages.Login;

using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Passwordless;

public class Login : PageModel {
    
    public Login(ThrowerDataContext dbContext, ILogger<Login> logger, IPasswordlessClient passwordlessClient)
    {
        _dbContext = dbContext;
        _logger = logger;
        _passwordlessClient = passwordlessClient;
    }
    
    private readonly IPasswordlessClient _passwordlessClient;
    private readonly ThrowerDataContext _dbContext;
    private readonly ILogger<Login> _logger;
    
    [BindProperty]
    public string Token { get; set; }
    
    [BindProperty]
    public string Alias { get; set; }
    
    public User SingleUser { get; private set; }
    
    public bool NeedsRegistration { get; private set; } = false;
    
    /// <summary>
    /// Base64 encoded CredentialId.
    /// </summary>
    [BindProperty]
    public string CredentialIdBase64 { get; set; }
    
    /// <summary>
    /// Base64 encoded public key.
    /// </summary>
    [BindProperty]
    public string PublicKeyBase64 { get; set; }
    
    /// <summary>
    /// Gets run when the page loads in.
    /// </summary>
    /// <returns>The content to give to the user.</returns>
    public IActionResult OnGet() {
        // check if a user exists
        User? temp = _dbContext.Users.FirstOrDefault();
        
        if (temp == null) {
            // No user yet — prompt registration
            NeedsRegistration = true;
        }
        
        // User exists — prompt authentication with passkey
        return Page();
    }
    
    public async Task<IActionResult> OnPostVerifySignInAsync() {
        try {
           
            Task<VerifiedUser> verifiedUser =  _passwordlessClient.VerifyAuthenticationTokenAsync(Token);
            
            // mark the user as signed in
            return RedirectToPage("/Index");
        }
        catch (PasswordlessApiException e) {
            ModelState.AddModelError(string.Empty, e.Message);
            return Page();
        }
    }
    
    public async Task<IActionResult> OnGetCreateTokenAsync(string username, string alias) {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(alias)) {
            // return an error if either is empty
            ModelState.AddModelError(string.Empty, "Username and device name are required.");
            return Page(); // redisplay the page with validation
        }
        
        // Create user if none exists
        User? user = _dbContext.Users.FirstOrDefault();
        
        if (user != null) {
            throw new UnreachableException("We should never be creating a second user.");
        }
        
        user = new User {
                        Username = username
                    };
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();
                    
        RegisterOptions payload = new (user.UserId.ToString(), alias) {
            Aliases = new HashSet<string> { alias }
        };
        
        HttpContext.Session.SetString("PendingAlias", alias);
        
        if (payload == null) {
            _logger.LogWarning("Payload is null!");
        }
        
        try {
            RegisterTokenResponse token = await _passwordlessClient.CreateRegisterTokenAsync(payload);
            
            return new JsonResult(token);
        }
        catch (PasswordlessApiException e)
        {
            return new JsonResult(e.Details)
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            };
        }
    }
    
    public async Task<IActionResult> OnPostRegisterPasskeyAsync() {
        string? expectedAlias = HttpContext.Session.GetString("PendingAlias");
        
        List<string> errors = new ();
        
        if (string.IsNullOrWhiteSpace(CredentialIdBase64)) {
            errors.Add("CredentialIdBase64 is missing.");
        }
        
        if (string.IsNullOrWhiteSpace(PublicKeyBase64)) {
            errors.Add("PublicKeyBase64 is missing.");
        }
        
        if (string.IsNullOrWhiteSpace(Alias)) {
            errors.Add("Alias is missing.");
        }
        
        if (Alias != expectedAlias) {
            errors.Add("Alias does not match.");
        }
        
        if (errors.Count > 0) {
            return BadRequest(new { Errors = errors });
        }
        
        // Make sure there is only one user.
        if (_dbContext.Users.Count() > 1) {
            throw new UnreachableException("There should never be more than one user.");
        }
        
        User? user = _dbContext.Users.FirstOrDefault();
        if (user == null) {
            return BadRequest("No user exists to attach passkey to.");
        }

        if (string.IsNullOrWhiteSpace(CredentialIdBase64) || string.IsNullOrWhiteSpace(PublicKeyBase64)) {
            return BadRequest("Missing credential data.");
        }

        PasskeyCredential passkey = new () {
            CredentialId = CredentialIdBase64,
            PublicKey = PublicKeyBase64,
            Counter = 0,
            User = user,
            Alius = Alias
        };
        
        _dbContext.Passkeys.Add(passkey);
        user.Passkeys.Add(passkey);
        await _dbContext.SaveChangesAsync();
        
        return new JsonResult(new { Success = true });
    }
}