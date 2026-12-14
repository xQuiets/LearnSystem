using System;
using System.Collections.Generic;
using LearnSystem.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace LearnSystem.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Discipline> Disciplines { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamQuestion> ExamQuestions { get; set; }

    public virtual DbSet<Option> Options { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    public virtual DbSet<UserProgress> UserProgresses { get; set; }

    public virtual DbSet<UserSystem> UserSystems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=LearnEmployes;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.30-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Discipline>(entity =>
        {
            entity.HasKey(e => e.IdDiscipline).HasName("PRIMARY");

            entity
                .ToTable("discipline")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.IdDiscipline).HasColumnName("idDiscipline");
            entity.Property(e => e.DescriptionDiscipline)
                .HasMaxLength(500)
                .HasColumnName("descriptionDiscipline");
            entity.Property(e => e.NameDiscipline)
                .HasMaxLength(150)
                .HasColumnName("nameDiscipline");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.IdExam).HasName("PRIMARY");

            entity
                .ToTable("exam", tb => tb.HasComment("Записи о сдаче экзаменов"))
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.IdUserSystem, "fk_exam_user_idx");

            entity.Property(e => e.IdExam)
                .HasComment("Идентификатор экзамена")
                .HasColumnName("idExam");
            entity.Property(e => e.ExamDate)
                .HasComment("Дата и время начала сдачи экзамена")
                .HasColumnType("datetime")
                .HasColumnName("examDate");
            entity.Property(e => e.IdUserSystem)
                .HasComment("Ссылка на пользователя")
                .HasColumnName("idUserSystem");

            entity.HasOne(d => d.IdUserSystemNavigation).WithMany(p => p.Exams)
                .HasForeignKey(d => d.IdUserSystem)
                .HasConstraintName("fk_exam_user");
        });

        modelBuilder.Entity<ExamQuestion>(entity =>
        {
            entity.HasKey(e => e.IdExamQuestion).HasName("PRIMARY");

            entity
                .ToTable("exam_question", tb => tb.HasComment("Список вопросов, выданных на экзамене, и ответы пользователя"))
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.IdExam, "fk_exam_question_exam_idx");

            entity.HasIndex(e => e.IdQuestion, "fk_exam_question_question_idx");

            entity.HasIndex(e => new { e.IdExam, e.IdQuestion }, "uq_exam_question").IsUnique();

            entity.Property(e => e.IdExamQuestion)
                .HasComment("Идентификатор записи")
                .HasColumnName("idExamQuestion");
            entity.Property(e => e.IdExam)
                .HasComment("Ссылка на экзамен")
                .HasColumnName("idExam");
            entity.Property(e => e.IdQuestion)
                .HasComment("Ссылка на вопрос")
                .HasColumnName("idQuestion");
            entity.Property(e => e.IsCorrect)
                .HasComment("Верно ли ответил пользователь (1 - да, 0 - нет)")
                .HasColumnName("isCorrect");
            entity.Property(e => e.SelectedOption)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("Выбранный пользователем ответ (A, B, C или D)")
                .HasColumnName("selectedOption");

            entity.HasOne(d => d.IdExamNavigation).WithMany(p => p.ExamQuestions)
                .HasForeignKey(d => d.IdExam)
                .HasConstraintName("fk_exam_question_exam");

            entity.HasOne(d => d.IdQuestionNavigation).WithMany(p => p.ExamQuestions)
                .HasForeignKey(d => d.IdQuestion)
                .HasConstraintName("fk_exam_question_question");
        });

        modelBuilder.Entity<Option>(entity =>
        {
            entity.HasKey(e => e.IdOption).HasName("PRIMARY");

            entity.ToTable("option");

            entity.HasIndex(e => e.QuestionId, "fk_option_question1_idx");

            entity.Property(e => e.IdOption)
                .HasComment("id вопроса")
                .HasColumnName("idOption");
            entity.Property(e => e.OptionLetter)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("хранит вариант ответа (абсд)")
                .HasColumnName("optionLetter");
            entity.Property(e => e.QuestionId)
                .HasComment("ссылка на вопрос")
                .HasColumnName("questionId");
            entity.Property(e => e.TextOption)
                .HasMaxLength(255)
                .HasComment("вариант ответа")
                .HasColumnName("textOption");

            entity.HasOne(d => d.Question).WithMany(p => p.Options)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_option_question1");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.IdQuestion).HasName("PRIMARY");

            entity
                .ToTable("question", tb => tb.HasComment("База вопросов"))
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.IdTopic, "fk_question_topic_idx");

            entity.Property(e => e.IdQuestion)
                .HasComment("Идентификатор вопроса")
                .HasColumnName("idQuestion");
            entity.Property(e => e.CorrectOption)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("Правильный ответ (A, B, C или D)")
                .HasColumnName("correctOption");
            entity.Property(e => e.Explanation)
                .HasMaxLength(255)
                .HasComment("Обоснование правильного ответа")
                .HasColumnName("explanation");
            entity.Property(e => e.IdTopic)
                .HasComment("Ссылка на тему")
                .HasColumnName("idTopic");
            entity.Property(e => e.TextQuestion)
                .HasMaxLength(255)
                .HasComment("Текст вопроса")
                .HasColumnName("textQuestion");

            entity.HasOne(d => d.IdTopicNavigation).WithMany(p => p.Questions)
                .HasForeignKey(d => d.IdTopic)
                .HasConstraintName("fk_question_topic");
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(e => e.IdTopic).HasName("PRIMARY");

            entity
                .ToTable("topic", tb => tb.HasComment("Темы для обучения"))
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.IdDiscipline, "fk_topic_discipline");

            entity.Property(e => e.IdTopic)
                .HasComment("Идентификатор темы")
                .HasColumnName("idTopic");
            entity.Property(e => e.DescriptionTopic)
                .HasMaxLength(300)
                .HasComment("Описание темы")
                .HasColumnName("descriptionTopic");
            entity.Property(e => e.IdDiscipline).HasColumnName("idDiscipline");
            entity.Property(e => e.NameTopic)
                .HasMaxLength(100)
                .HasComment("Название темы")
                .HasColumnName("nameTopic");

            entity.HasOne(d => d.IdDisciplineNavigation).WithMany(p => p.Topics)
                .HasForeignKey(d => d.IdDiscipline)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_topic_discipline");
        });

        modelBuilder.Entity<UserProgress>(entity =>
        {
            entity.HasKey(e => e.IdUserProgress).HasName("PRIMARY");

            entity
                .ToTable("user_progress", tb => tb.HasComment("Прогресс изучения вопросов пользователями"))
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.IdQuestion, "fk_progress_question_idx");

            entity.HasIndex(e => new { e.IdUserSystem, e.IdQuestion }, "uq_user_question").IsUnique();

            entity.Property(e => e.IdUserProgress)
                .HasComment("Идентификатор записи прогресса")
                .HasColumnName("idUserProgress");
            entity.Property(e => e.IdQuestion)
                .HasComment("Ссылка на вопрос")
                .HasColumnName("idQuestion");
            entity.Property(e => e.IdUserSystem)
                .HasComment("Ссылка на пользователя")
                .HasColumnName("idUserSystem");
            entity.Property(e => e.LastUpdated)
                .HasComment("Дата и время последнего ответа")
                .HasColumnType("datetime")
                .HasColumnName("lastUpdated");
            entity.Property(e => e.QuestionStatus)
                .HasComment("Статус изучения (new, red, yellow, green)")
                .HasColumnType("enum('new','red','yellow','green')")
                .HasColumnName("questionStatus");

            entity.HasOne(d => d.IdQuestionNavigation).WithMany(p => p.UserProgresses)
                .HasForeignKey(d => d.IdQuestion)
                .HasConstraintName("fk_progress_question");

            entity.HasOne(d => d.IdUserSystemNavigation).WithMany(p => p.UserProgresses)
                .HasForeignKey(d => d.IdUserSystem)
                .HasConstraintName("fk_progress_user");
        });

        modelBuilder.Entity<UserSystem>(entity =>
        {
            entity.HasKey(e => e.IdUserSystem).HasName("PRIMARY");

            entity
                .ToTable("user_system", tb => tb.HasComment("Пользователи системы"))
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.Login, "login_UNIQUE").IsUnique();

            entity.Property(e => e.IdUserSystem)
                .HasComment("Идентификатор пользователя")
                .HasColumnName("idUserSystem");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasComment("Имя пользователя")
                .HasColumnName("firstName");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasComment("Фамилия пользователя")
                .HasColumnName("lastName");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasComment("Логин для входа в систему")
                .HasColumnName("login");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(64)
                .HasComment("Хеш пароля (SHA256)")
                .HasColumnName("password_hash");
            entity.Property(e => e.Role)
                .HasDefaultValueSql("'user'")
                .HasComment("Роль пользователя")
                .HasColumnType("enum('admin','user')")
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
