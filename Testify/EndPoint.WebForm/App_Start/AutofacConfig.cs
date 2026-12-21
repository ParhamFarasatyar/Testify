using Autofac;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Application.BaseInfos.ExamAttemptsManagement.CheckStudentExamAttempt;
using Testify.Application.BaseInfos.ExamAttemptsManagement.GetAllExamAttempts;
using Testify.Application.BaseInfos.ExamAttemptsManagement.GetExamAttemptById;
using Testify.Application.BaseInfos.ExamAttemptsManagement.SubmitExamAttempt;
using Testify.Application.BaseInfos.ExamManagement.CreateExam;
using Testify.Application.BaseInfos.ExamManagement.DeleteExam;
using Testify.Application.BaseInfos.ExamManagement.GetExamById;
using Testify.Application.BaseInfos.ExamManagement.GetExamByToken;
using Testify.Application.BaseInfos.ExamManagement.RateExam;
using Testify.Application.BaseInfos.ExamManagement.SearchExams;
using Testify.Application.BaseInfos.ExamManagement.UpdateExam;
using Testify.Application.BaseInfos.PersonManagement.SearchPersons;
using Testify.Application.BaseInfos.QuestionManagement.CreateQuestion;
using Testify.Application.BaseInfos.QuestionManagement.CreateQuestionOption;
using Testify.Application.BaseInfos.QuestionManagement.SearchQuestionOptions;
using Testify.Application.BaseInfos.QuestionManagement.SearchQuestions;
using Testify.Application.BaseInfos.Security;
using Testify.Application.BaseInfos.UserManagement.CreateUser;
using Testify.Application.BaseInfos.UserManagement.DeleteUser;
using Testify.Application.BaseInfos.UserManagement.GetUserById;
using Testify.Application.BaseInfos.UserManagement.LoginUser;
using Testify.Application.BaseInfos.UserManagement.SearchUsers;
using Testify.Application.BaseInfos.UserManagement.UpdateUser;
using Testify.Application.Common.GetPage;
using Testify.Application.SystemManagement.LogManagement.CreateLog;
using Testify.Application.SystemManagement.LogManagement.GetLogs;
using Testify.Persistence.Contexts;
using Testify.Persistence.DataAccess.BaseInfos.ExamAttemptManagement;
using Testify.Persistence.DataAccess.BaseInfos.ExamManagement;
using Testify.Persistence.DataAccess.BaseInfos.PersonManagement;
using Testify.Persistence.DataAccess.BaseInfos.QuestionManagement;
using Testify.Persistence.DataAccess.BaseInfos.Security;
using Testify.Persistence.DataAccess.BaseInfos.UserManagement;
using Testify.Persistence.DataAccess.SystemManagement.LogManagement;

namespace EndPoint.WebForm;

public static class AutofacConfig
{
    public static IContainer BuildContainer()
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<DataBaseContext>().As<IDb>().InstancePerRequest();

        builder.RegisterType<UserDataAccess>().As<IUserDataAccess>().InstancePerRequest();

        builder.RegisterType<CreateUser>().As<ICreateUser>().InstancePerRequest();

        builder.RegisterType<LoginUser>().As<ILoginUser>().InstancePerRequest();

        builder.RegisterType<SearchUsers>().As<ISearchUsers>().InstancePerRequest();

        builder.RegisterType<DeleteUser>().As<IDeleteUser>().InstancePerRequest();

        builder.RegisterType<UpdateUser>().As<IUpdateUser>().InstancePerRequest();

        builder.RegisterType<Pbkdf2PasswordHasher>().As<IPasswordHasher>().InstancePerRequest();

        builder.RegisterType<GetUserById>().As<IGetUserById>().InstancePerRequest();

        builder.RegisterType<SearchPersons>().As<ISearchPersons>().InstancePerRequest();

        builder.RegisterType<PersonDataAccess>().As<IPersonDataAccess>().InstancePerRequest();

        builder.RegisterType<GetPage>().As<IGetPage>().InstancePerRequest();

        builder.RegisterType<CreateLog>().As<ICreateLog>().InstancePerRequest();

        builder.RegisterType<LogDataAccess>().As<ILogDataAccess>().InstancePerRequest();

        builder.RegisterType<GetLogs>().As<IGetLogs>().InstancePerRequest();

        builder.RegisterType<ExamDataAcces>().As<IExamDataAccess>().InstancePerRequest();

        builder.RegisterType<QuestionDataAccess>().As<IQuestionDataAccess>().InstancePerRequest();

        builder.RegisterType<QuestionOptionDataAccess>().As<IQuestionOptionDataAccess>().InstancePerRequest();

        builder.RegisterType<CreateExam>().As<ICreateExam>().InstancePerRequest();

        builder.RegisterType<CreateQuestion>().As<ICreateQuestion>().InstancePerRequest();

        builder.RegisterType<CreateQuestionOption>().As<ICreateQuestionOption>().InstancePerRequest();

        builder.RegisterType<SearchExams>().As<ISearchExams>().InstancePerRequest();

        builder.RegisterType<DeleteExam>().As<IDeleteExam>().InstancePerRequest();

        builder.RegisterType<GetExamById>().As<IGetExamById>().InstancePerRequest();

        builder.RegisterType<SearchQuestions>().As<ISearchQuestions>().InstancePerRequest();

        builder.RegisterType<SearchQuestionOptions>().As<ISearchQuestionOptions>().InstancePerRequest();

        builder.RegisterType<UpdateExam>().As<IUpdateExam>().InstancePerRequest();

        builder.RegisterType<GetAllExamAttempts>().As<IGetAllExamAttempts>().InstancePerRequest();

        builder.RegisterType<ExamAttemptDataAccess>().As<IExamAttemptDataAccess>().InstancePerRequest();

        builder.RegisterType<AnswerDataAccess>().As<IAnswerDataAccess>().InstancePerRequest();

        builder.RegisterType<GetExamAttemptById>().As<IGetExamAttemptById>().InstancePerRequest();

        builder.RegisterType<CheckStudentExamAttempt>().As<ICheckStudentExamAttempt>().InstancePerRequest();

        builder.RegisterType<GetExamByToken>().As<IGetExamByToken>().InstancePerRequest();

        builder.RegisterType<SubmitExamAttempt>().As<ISubmitExamAttempt>().InstancePerRequest();

        builder.RegisterType<RateExam>().As<IRateExam>().InstancePerRequest();

        return builder.Build();
    }
}