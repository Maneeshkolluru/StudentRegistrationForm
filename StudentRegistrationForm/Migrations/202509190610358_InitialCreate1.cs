namespace StudentRegistrationForm.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TblMarks",
                c => new
                    {
                        SerialNo = c.Int(nullable: false, identity: true),
                        StuID = c.Int(nullable: false),
                        ClassID = c.Int(nullable: false),
                        SubjectID = c.Int(nullable: false),
                        Marks = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.SerialNo);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.TblMarks");
        }
    }
}
