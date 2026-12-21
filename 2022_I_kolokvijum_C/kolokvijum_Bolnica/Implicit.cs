global using Microsoft.EntityFrameworkCore; // ovo je za bazu podataka (DbContext, DbSet, ToListAsync() itd)
global using Microsoft.AspNetCore.Mvc; // ovo je za kontrolere ([HttpGet], [HttpPost], ControllerBase)
global using kolokvijum_Bolnica.Models; // ovo je da kontroleri automatski vide nase klase
global using System.ComponentModel.DataAnnotations; // ovo je da mozemo da koristimo oznaku [Key] pk
global using System.ComponentModel.DataAnnotations.Schema;// ovo je za [NotMapped] (racunamo neke vrednosti koje ne idu u bazu ostaju lokalno npr prosecna ocena)
global using System.Text.Json.Serialization;