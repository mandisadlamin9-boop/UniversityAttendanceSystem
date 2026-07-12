namespace UniversityAttendanceSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAccountRelationship : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Lecturers", "AccountId", c => c.Int());
            AddColumn("dbo.Students", "AccountId", c => c.Int());
            CreateIndex("dbo.Lecturers", "AccountId");
            CreateIndex("dbo.Students", "AccountId");
            AddForeignKey("dbo.Lecturers", "AccountId", "dbo.Accounts", "AccountId");
            AddForeignKey("dbo.Students", "AccountId", "dbo.Accounts", "AccountId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Students", "AccountId", "dbo.Accounts");
            DropForeignKey("dbo.Lecturers", "AccountId", "dbo.Accounts");
            DropIndex("dbo.Students", new[] { "AccountId" });
            DropIndex("dbo.Lecturers", new[] { "AccountId" });
            DropColumn("dbo.Students", "AccountId");
            DropColumn("dbo.Lecturers", "AccountId");
        }
    }
}
