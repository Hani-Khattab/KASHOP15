using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client.NativeInterop;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;

namespace KASHOP.BLL
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<ApplicationUser> _signinManager;
        private readonly IEmailService _emailService;

        public AuthService(UserManager<ApplicationUser> userManager , IConfiguration configuration,ITokenService tokenService ,
            SignInManager<ApplicationUser>signinManager, IEmailService EmailService)
        {
            _userManager = userManager;
            _configuration = configuration;
           _tokenService = tokenService;
            _signinManager = signinManager;
            _emailService = EmailService;
        }

       public async Task<Result<bool>>RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user,request.Password);

            if (!result.Succeeded)
                return Result<bool>.Validation(result.Errors.Select(e => e.Description).ToList());

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var link = $"https://localhost:7286/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(user.Email, "Confirm Your Email", "" +
                "<div>" +
                $"<h2>Welcome {user.UserName}</h2>" +
                $"<p> Please confirm your email by clicking the link below: </p>" +
                $"<a href= '{link}' > Confirm Email </a>" +
                "</div>"
                );

            await _userManager.AddToRoleAsync(user,"User");
            return Result<bool>.Success(true);

            
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
               if (user is null)
                return Result<LoginResponse>.UnAuthorized(["invalid email or password"]);

            var result = await _signinManager.CheckPasswordSignInAsync(user , request.Password , true);

            if (result.IsNotAllowed)
            {
                return Result<LoginResponse>.UnAuthorized(["Please Confirm Your Email"]);
            }

            if (result.IsLockedOut)
                return Result<LoginResponse>.UnAuthorized(["Account currently is locked "]);


            if (!result.Succeeded)
                return Result<LoginResponse>.UnAuthorized(["invalid email or password"]);


            var token = await _tokenService.GenerateJwt(user);
            return Result<LoginResponse>.Success(new LoginResponse { Token = token });

        }

        public async Task<Result<bool>>ConfirmEmailAsync(string userId , string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            return Result<bool>.Validation(["invalid confirmation Link"]);

            if (user.EmailConfirmed)
                return Result<bool>.Success(true);

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded? Result<bool>.Success(true):Result<bool>.Validation (["Invalid or expired confirmation link"]);
    }
    }
    }

