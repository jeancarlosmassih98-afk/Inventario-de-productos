using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace InventarioProductos
{
    // ==================== DbContext ====================
    public class InventarioContext : DbContext
    {
        static InventarioContext()
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<InventarioContext>());
        }

        public InventarioContext()
            : base(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventarioProductosDB;Integrated Security=True")
        {
        }

        public DbSet<Productos> Productos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Productos>().ToTable("Productos");
            modelBuilder.Entity<Productos>().HasKey(p => p.id);
            modelBuilder.Entity<Productos>().Property(p => p.Producto).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Productos>().Property(p => p.Precio).HasPrecision(18, 2);
        }
    }

    // ==================== REPOSITORIO (CRUD con Entity Framework) ====================
    public class RepositorioInventario
    {
        // CREATE
        public void Registrar(Productos p)
        {
            using (var db = new InventarioContext())
            {
                db.Productos.Add(p);
                db.SaveChanges();
            }
        }

        // READ - todos
        public List<Productos> MostrarTodos()
        {
            using (var db = new InventarioContext())
            {
                return db.Productos.OrderBy(x => x.id).ToList();
            }
        }

        // READ - por Id
        public Productos BuscarPorId(int id)
        {
            using (var db = new InventarioContext())
            {
                return db.Productos.Find(id);
            }
        }

        // UPDATE - precio
        public bool ActualizarPrecio(int id, decimal precio)
        {
            using (var db = new InventarioContext())
            {
                var p = db.Productos.Find(id);
                if (p == null) return false;
                p.Precio = precio;
                db.SaveChanges();
                return true;
            }
        }

        // UPDATE - stock
        public bool ActualizarStock(int id, int stock)
        {
            using (var db = new InventarioContext())
            {
                var p = db.Productos.Find(id);
                if (p == null) return false;
                p.Stock = stock;
                db.SaveChanges();
                return true;
            }
        }

        // DELETE
        public bool Eliminar(int id)
        {
            using (var db = new InventarioContext())
            {
                var p = db.Productos.Find(id);
                if (p == null) return false;
                db.Productos.Remove(p);
                db.SaveChanges();
                return true;
            }
        }
    }
}
