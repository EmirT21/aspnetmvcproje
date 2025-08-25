using Microsoft.AspNetCore.Mvc;
using HizmetKapinizda.Models;
using hizmetkapınızda.Data;
using System;
using System.Linq;
using hizmetkapınızda.Models;

namespace HizmetKapinizda.Controllers
{
    public class UstaController : Controller
    {
        private readonly HizmetDbContext _context;

        public UstaController(HizmetDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UstaRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!model.KVKKApproved)
            {
                TempData["Error"] = "KVKK kabul etmelisiniz!";
                return View(model);
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            var user = new User
            {
                RoleId = 1, // Usta rolü
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                EmailVerified = false,
                TCIdentity = null,
                BirthDate = null,
                Address = model.Adres,
                City = model.Il,
                District = model.Ilce,
                AvatarUrl = null,
                Balance = 300,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsDeleted = false,
                DeleteRequestedAt = null,
                Category = string.Join(",", model.Categories)
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Kayıt başarılı!";
            return RedirectToAction("Welcome", new { name = user.FullName });
        }

        [HttpGet]
        public IActionResult Welcome(string name)
        {
            ViewBag.Name = name;
            return View();
        }
    }
}
