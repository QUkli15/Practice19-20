using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.ComponentModel.DataAnnotations;


namespace Models
{
    public class Группы
    {
        [Key]  // ← ВАЖНО!
        public int КодГруппы { get; set; }

        public string НаименованиеГруппы { get; set; } = null!;

        public virtual ICollection<Ценник> Ценники { get; set; } = new List<Ценник>();
    }

    public class Поставщик
    {
        [Key]   // ← ВАЖНО! EF Core теперь видит первичный ключ
        public int КодПоставщика { get; set; }

        public string НаименованиеПоставщика { get; set; } = null!;
        public string Адрес { get; set; } = null!;
        public string Телефон { get; set; } = null!;

        public virtual ICollection<Поступления> Поступления { get; set; } = new List<Поступления>();
    }
    public class Ценник
    {
        [Key]
        public int КодТовара { get; set; }

        public string НаименованиеТовара { get; set; } = null!;
        public int КодГруппы { get; set; }
        public string ЕдИзмерения { get; set; } = null!;
        public decimal Цена { get; set; }

        public virtual Группы Группа { get; set; } = null!;
        public virtual ICollection<Поступления> Поступления { get; set; } = new List<Поступления>();
        public virtual ICollection<Продажи> Продажи { get; set; } = new List<Продажи>();
        public virtual Остаток? Остаток { get; set; }
    }




    public class Поступления
    {
        [Key]   // ← ВАЖНО: первичный ключ
        public int НомерНакладной { get; set; }

        public int КодТовара { get; set; }
        public int КоличествоПоступило { get; set; }
        public DateTime ДатаПоступления { get; set; }
        public int КодПоставщика { get; set; }

        public virtual Ценник Товар { get; set; } = null!;
        public virtual Поставщик Поставщик { get; set; } = null!;
    }
    public class SupplyInfo
    {
        public int КодПоставщика { get; set; }
        public string НаименованиеПоставщика { get; set; } = null!;
        public string НаименованиеТовара { get; set; } = null!;
        public DateTime ДатаПоступления { get; set; }
        public int КоличествоПоступило { get; set; }
    }

    // DTO для Задания 3: Продажи за месяц
    public class MonthlySalesInfo
    {
        public string НаименованиеТовара { get; set; } = null!;
        public int ВсегоПродано { get; set; }
    }

    public class Продажи
    {
        [Key]
        public int НомерЧека { get; set; }

        public int КодТовара { get; set; }
        public int КоличествоПродано { get; set; }
        public DateTime ДатаПродажи { get; set; }

        public virtual Ценник Товар { get; set; } = null!;
    }


    public class Остаток
    {
        public int КодТовара { get; set; }   // FK + PK
        public int ОстатокНаКонецНедели { get; set; }

        public virtual Ценник Товар { get; set; } = null!;
    }


    public class ShopContext : DbContext
    {
        public DbSet<Группы> Группы { get; set; }
        public DbSet<Ценник> Ценник { get; set; }
        public DbSet<Поставщик> Поставщик { get; set; }
        public DbSet<Поступления> Поступления { get; set; }
        public DbSet<Продажи> Продажи { get; set; }
        public DbSet<Остаток> Остаток { get; set; }

        public DbSet<SupplyInfo> SupplyInfos { get; set; }
        public DbSet<MonthlySalesInfo> MonthlySalesInfos { get; set; }

        public List<SupplyInfo> GetSupplyInfo()
        {
            string sql = @"
            SELECT 
                p.КодПоставщика,
                p.НаименованиеПоставщика,
                t.НаименованиеТовара,
                pr.ДатаПоступления,
                pr.КоличествоПоступило
            FROM Поступления pr
            INNER JOIN Поставщик p ON pr.КодПоставщика = p.КодПоставщика
            INNER JOIN Ценник t ON pr.КодТовара = t.КодТовара
            ORDER BY pr.ДатаПоступления DESC";

            return this.Set<SupplyInfo>()
                .FromSqlRaw(sql)
                .ToList();
        }

        public List<MonthlySalesInfo> GetMonthlySales(int year, int month)
        {
            // Используем параметризованный запрос для защиты от SQL-инъекций
            string sql = @"
            SELECT 
                t.НаименованиеТовара,
                SUM(s.КоличествоПродано) AS ВсегоПродано
            FROM Продажи s
            INNER JOIN Ценник t ON s.КодТовара = t.КодТовара
            WHERE YEAR(s.ДатаПродажи) = {0}
              AND MONTH(s.ДатаПродажи) = {1}
            GROUP BY t.НаименованиеТовара
            ORDER BY ВсегоПродано DESC";

            return this.Set<MonthlySalesInfo>()
                .FromSqlRaw(sql, year, month)
                .ToList();
        }

        public List<SupplyInfo> GetSupplyInfoAlt()
        {
            string sql = @"SELECT ...";
            return Database.SqlQueryRaw<SupplyInfo>(sql).ToList();
        }

        public List<MonthlySalesInfo> GetCurrentMonthSales()
        {
            return GetMonthlySales(DateTime.Now.Year, DateTime.Now.Month);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=Tovari;Trusted_Connection=True;Encrypt=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Группы
            modelBuilder.Entity<Группы>()
                .HasKey(g => g.КодГруппы);

            // Поставщик
            modelBuilder.Entity<Поставщик>()
                .HasKey(p => p.КодПоставщика);

            // Ценник
            modelBuilder.Entity<Ценник>()
                .HasKey(t => t.КодТовара);

            modelBuilder.Entity<Ценник>()
                .HasOne(t => t.Группа)
                .WithMany(g => g.Ценники)
                .HasForeignKey(t => t.КодГруппы);

            // Поступления
            modelBuilder.Entity<Поступления>()
                .HasKey(p => p.НомерНакладной);

            modelBuilder.Entity<Поступления>()
                .HasOne(p => p.Товар)
                .WithMany(t => t.Поступления)
                .HasForeignKey(p => p.КодТовара);

            modelBuilder.Entity<Поступления>()
                .HasOne(p => p.Поставщик)
                .WithMany(s => s.Поступления)
                .HasForeignKey(p => p.КодПоставщика);

            // Продажи
            modelBuilder.Entity<Продажи>()
                .HasKey(p => p.НомерЧека);

            modelBuilder.Entity<Продажи>()
                .HasOne(p => p.Товар)
                .WithMany(t => t.Продажи)
                .HasForeignKey(p => p.КодТовара);

            // Остаток (1:1)
            modelBuilder.Entity<Остаток>()
                .HasKey(o => o.КодТовара);

            modelBuilder.Entity<Остаток>()
                .HasOne(o => o.Товар)
                .WithOne(t => t.Остаток)
                .HasForeignKey<Остаток>(o => o.КодТовара);

            modelBuilder.Entity<SupplyInfo>().HasNoKey().ToView(null);
            modelBuilder.Entity<MonthlySalesInfo>().HasNoKey().ToView(null);
        }




    }


}
