using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Models;

namespace LMS.Configures
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.ToTable("Members");
            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(m => m.Address)
                .HasMaxLength(100);

            builder.Property(m => m.MembershipDate)
                .IsRequired()
                .HasDefaultValueSql("GetDate()");

            builder.Property(m => m.Status)
                .HasConversion<string>()
                .IsRequired();

            builder.HasData(
                new Member
                {
                    Id = 1,
                    Name = "Ali Hassan",
                    Email = "ali.hassan@example.com",
                    PhoneNumber = "01015551111",
                    Address = "12 Nile St, Cairo",
                    MembershipDate = new DateTime(2023, 1, 15),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 2,
                    Name = "Sara Mahmoud",
                    Email = "sara.mahmoud@example.com",
                    PhoneNumber = "01025552222",
                    Address = "45 Zamalek, Cairo",
                    MembershipDate = new DateTime(2023, 3, 10),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 3,
                    Name = "Omar Youssef",
                    Email = "omar.youssef@example.com",
                    PhoneNumber = "01035553333",
                    Address = "89 Downtown, Alexandria",
                    MembershipDate = new DateTime(2023, 6, 5),
                    Status = MemberStatus.Suspended
                },
                new Member
                {
                    Id = 4,
                    Name = "Mona Said",
                    Email = "mona.said@example.com",
                    PhoneNumber = "01045554444",
                    Address = "22 Garden City, Cairo",
                    MembershipDate = new DateTime(2024, 2, 18),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 5,
                    Name = "Khaled Nabil",
                    Email = "khaled.nabil@example.com",
                    PhoneNumber = "01055555555",
                    Address = "77 El-Maadi, Cairo",
                    MembershipDate = new DateTime(2024, 9, 1),
                    Status = MemberStatus.Suspended
                },
                new Member
                {
                    Id = 6,
                    Name = "Heba Fathy",
                    Email = "heba.fathy@example.com",
                    PhoneNumber = "01065556666",
                    Address = "34 Tanta St, Giza",
                    MembershipDate = new DateTime(2024, 7, 21),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 7,
                    Name = "Mohamed Adel",
                    Email = "mohamed.adel@example.com",
                    PhoneNumber = "01075557777",
                    Address = "5 El-Montaza, Alexandria",
                    MembershipDate = new DateTime(2022, 11, 30),
                    Status = MemberStatus.Suspended
                },
                new Member
                {
                    Id = 8,
                    Name = "Nour El-Sherif",
                    Email = "nour.elsherif@example.com",
                    PhoneNumber = "01085558888",
                    Address = "9 Heliopolis, Cairo",
                    MembershipDate = new DateTime(2024, 1, 12),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 9,
                    Name = "Farida Gamal",
                    Email = "farida.gamal@example.com",
                    PhoneNumber = "01095559999",
                    Address = "65 Mansoura Rd, Mansoura",
                    MembershipDate = new DateTime(2023, 9, 5),
                    Status = MemberStatus.Suspended
                },
                new Member
                {
                    Id = 10,
                    Name = "Youssef Ibrahim",
                    Email = "youssef.ibrahim@example.com",
                    PhoneNumber = "01106661111",
                    Address = "2 Sporting, Alexandria",
                    MembershipDate = new DateTime(2022, 12, 10),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 11,
                    Name = "Rana Magdy",
                    Email = "rana.magdy@example.com",
                    PhoneNumber = "01116662222",
                    Address = "31 Shubra St, Cairo",
                    MembershipDate = new DateTime(2024, 5, 9),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 12,
                    Name = "Mostafa Kamal",
                    Email = "mostafa.kamal@example.com",
                    PhoneNumber = "01126663333",
                    Address = "7 Fayoum Rd, Giza",
                    MembershipDate = new DateTime(2023, 4, 22),
                    Status = MemberStatus.Suspended
                },
                new Member
                {
                    Id = 13,
                    Name = "Dina Lotfy",
                    Email = "dina.lotfy@example.com",
                    PhoneNumber = "01136664444",
                    Address = "56 Port Said Rd, Ismailia",
                    MembershipDate = new DateTime(2023, 8, 14),
                    Status = MemberStatus.Active
                },
                new Member
                {
                    Id = 14,
                    Name = "Hossam Reda",
                    Email = "hossam.reda@example.com",
                    PhoneNumber = "01146665555",
                    Address = "12 Luxor St, Luxor",
                    MembershipDate = new DateTime(2022, 10, 1),
                    Status = MemberStatus.Suspended
                },
                new Member
                {
                    Id = 15,
                    Name = "Layla Tarek",
                    Email = "layla.tarek@example.com",
                    PhoneNumber = "01156666666",
                    Address = "19 Aswan Rd, Aswan",
                    MembershipDate = new DateTime(2024, 6, 30),
                    Status = MemberStatus.Active
                }
            );

        }
    }
}
