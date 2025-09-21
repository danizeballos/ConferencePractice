using Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Configuration
{
    public class ContactConfiguration : EntityTypeConfiguration<Contact>
    {
        #region Others

        public ContactConfiguration()
        {
            HasKey(k => new { k.Id });
            Property(p => p.DocumentNumber).HasMaxLength(20);
            Property(p => p.FirstName).HasMaxLength(50);
            Property(p => p.LastName).HasMaxLength(50);
            Property(p => p.Phone).HasMaxLength(50);
            Property(p => p.Email).HasMaxLength(100);
            Property(p => p.Ocupation).HasMaxLength(100);
            ToTable("Contact");
        }

        #endregion
    }
}
