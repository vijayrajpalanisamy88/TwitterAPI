using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Database;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Blogger.v3;
using Google.Apis.Blogger.v3.Data;
using Google.Apis.Services;
using Newtonsoft.Json.Linq;

namespace CryptoQuizBlogWriteBlog
{
    class Program
    {
        public class MCQQuestion
        {
            public string Question { get; set; }
            public List<string> Options { get; set; }
            public string CorrectAnswer { get; set; }
            public int CorrectAnswerIndex { get; set; }
        }

        public class Datum
        {
            public int Id { get; set; }
            public string Headline { get; set; }
            public string Text { get; set; }
            public string Date { get; set; }
        }

        public class Root
        {
            public List<Datum> Data { get; set; }
            public int TotalPages { get; set; }
        }

        static async Task Main(string[] args)
        {
            string clientId = "654909634468-g97rqpdsnvg000pb5sqtdj6pgr65kek5.apps.googleusercontent.com";
            string clientSecret = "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";
            string blogId = "818962390186800631";

            FirebaseClient firebaseClient = new FirebaseClient("https://cryptotalkiesqabot-default-rtdb.firebaseio.com/");
            UserCredential credential = GetCredential(clientId, clientSecret);
            BloggerService service = new BloggerService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "CryptoQuizBlog"
            });

            var quizQuestions = await FetchQuizQuestions(firebaseClient);
            await PostQuizQuestionsToBlogger(quizQuestions, service, blogId);
        }

        static UserCredential GetCredential(string clientId, string clientSecret)
        {
           
            return GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                },
                new[] { BloggerService.Scope.Blogger },
                "user",
                System.Threading.CancellationToken.None,
                new Google.Apis.Util.Store.FileDataStore("Blogger.PostExample.Auth.Store")
           
            ).Result;
        }

        static async Task<List<MCQQuestion>> FetchQuizQuestions(FirebaseClient firebaseClient)
        {
            var quizQuestions = new List<MCQQuestion>();
            var firebaseResponse = await firebaseClient.Child("mcq_questions").OnceAsync<JObject>();

            foreach (var item in firebaseResponse)
            {
                var quizQuestion = item.Object.ToObject<MCQQuestion>();
                quizQuestions.Add(quizQuestion);
            }

            return quizQuestions;
        }

        static async Task PostQuizQuestionsToBlogger(List<MCQQuestion> quizQuestions, BloggerService bloggerService, string blogId)
        {
            foreach (var question in quizQuestions)
            {
                var postContent = $"<h2>{question.Question}</h2><div style='padding-left: 20px;'>";

                for (int i = 0; i < question.Options.Count; i++)
                {
                    postContent += $"<p><input type='radio' name='question_{question.Question}' value='{i}'> {question.Options[i]}</p>";
                }

                postContent += $"</div><input type='hidden' name='correct_answer_{question.Question}' value='{question.CorrectAnswerIndex}'>";

                var post = new Post
                {
                    Content = postContent,
                    Title = "Quiz Question",
                    Labels = new List<string> { "Crypto quiz" },
                    Blog = new Post.BlogData { Id = blogId }
                };

                try
                {
                    Post insertedPost = bloggerService.Posts.Insert(post, blogId).Execute();
                    Console.WriteLine("Post created successfully. Post URL: " + insertedPost.Url);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
            Console.WriteLine("Quiz questions posted successfully!");
        }
    }

    public class MCQQuestion
    {
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
        public int CorrectAnswerIndex { get; set; }
    }
}
