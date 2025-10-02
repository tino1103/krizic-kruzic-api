using System;
using KrizicKruzicApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace KrizicKruzicApi.Migrations
{
    [DbContext(typeof(AplikacijaKontekst))]
    [Migration("20250929084348_PocetnaMigracija")]
    partial class PocetnaMigracija
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "9.0.9");

            modelBuilder.Entity("KrizicKruzicApi.Models.Igra", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int?>("DrugiIgracId")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Ploca")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<int?>("PobjednikId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("PrviIgracId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("Status")
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("VrijemePocetka")
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("DrugiIgracId");

                    b.HasIndex("PobjednikId");

                    b.HasIndex("PrviIgracId");

                    b.ToTable("Igre");
                });

            modelBuilder.Entity("KrizicKruzicApi.Models.Korisnik", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("KorisnickoIme")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("LozinkaHash")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Korisnici");
                });

            modelBuilder.Entity("KrizicKruzicApi.Models.Potez", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("IgraId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("IgracId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("Pozicija")
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("Vrijeme")
                        .HasColumnType("TEXT");

                    b.Property<string>("Znak")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("IgraId");

                    b.HasIndex("IgracId");

                    b.ToTable("Potezi");
                });

            modelBuilder.Entity("KrizicKruzicApi.Models.Igra", b =>
                {
                    b.HasOne("KrizicKruzicApi.Models.Korisnik", "DrugiIgrac")
                        .WithMany("IgreKaoDrugi")
                        .HasForeignKey("DrugiIgracId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("KrizicKruzicApi.Models.Korisnik", "Pobjednik")
                        .WithMany()
                        .HasForeignKey("PobjednikId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("KrizicKruzicApi.Models.Korisnik", "PrviIgrac")
                        .WithMany("IgreKaoPrvi")
                        .HasForeignKey("PrviIgracId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("DrugiIgrac");

                    b.Navigation("Pobjednik");

                    b.Navigation("PrviIgrac");
                });

            modelBuilder.Entity("KrizicKruzicApi.Models.Potez", b =>
                {
                    b.HasOne("KrizicKruzicApi.Models.Igra", "Igra")
                        .WithMany()
                        .HasForeignKey("IgraId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("KrizicKruzicApi.Models.Korisnik", "Igrac")
                        .WithMany()
                        .HasForeignKey("IgracId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Igra");

                    b.Navigation("Igrac");
                });

            modelBuilder.Entity("KrizicKruzicApi.Models.Korisnik", b =>
                {
                    b.Navigation("IgreKaoDrugi");

                    b.Navigation("IgreKaoPrvi");
                });
#pragma warning restore 612, 618
        }
    }
}
