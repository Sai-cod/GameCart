
using GameCart.DTOs.Auth;
using GameCart.Models;
using GameCart.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GameCart.Controllers.Auth;

[ApiController]
[Route("api/auth/customer")]
public class CustomerAuthController(
    UserManager<Customer> userManager,
    SignInManager<Customer> signInManager,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    // Customer Registration
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterCustomerDto request)
    {
        var existingCustomer = await userManager.FindByEmailAsync(
            request.Email);

        if (existingCustomer is not null)
        {
            return Conflict(new
            {
                message = "An account with this email already exists."
            });
        }

        var customer = new Customer
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            UserName = request.Email.Trim(),
            IsActive = true
        };

        var result = await userManager.CreateAsync(
            customer,
            request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = "Customer registration failed.",
                errors = result.Errors.Select(error => error.Description)
            });
        }

        return Ok(new
        {
            message = "Customer registered successfully."
        });
    }

    // Customer Login
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginCustomerDto request)
    {
        var customer = await userManager.FindByEmailAsync(
            request.Email.Trim());

        if (customer is null || !customer.IsActive)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            customer,
            request.Password,
            lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var token = jwtTokenService.GenerateToken(
            customer.Id,
            "Customer");

        return Ok(new
        {
            accessToken = token,
            tokenType = "Bearer",
            expiresIn = 3600,
            customerId = customer.Id,
            fullName = customer.FullName,
            email = customer.Email,
            role = "Customer"
        });
    }
}
