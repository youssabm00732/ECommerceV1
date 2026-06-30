
using E_CommerceSess01.Extentions;
using Ecommerce.Application;
using Ecommerce.Infrastructure;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_CommerceSess01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // bdl ma a7ot object al Context hna fel DI Container = a7oto fel InfraStructure Services Class 
            //builder.Services.AddDbContext<StoreDbContext>(Options =>
            //{
            //    Options.UseSqlServer(builder.Configuration.GetConnectionString("StoreDbConnection"));
            //});
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            await app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

            #region Session01

            #region What Is API ? 
            /*
              Application programming interface -> API 
              APi hwa interface ben al Applications bysa3d anhom ytwaslo m3 b3d 
              al twasol da 3n tri2 anhom yb3to w ya5do data btween each other .. wel data de btro7 wtigy bel API 3la Hy2t Json File 
              for exampel : 
              front-end mobile app (React.js) 3ayz GetALL Member -> yb3t Get request ll back-end app Asp.net App (another app) 
              fa al Backend APP -> Database ygib al Data w yrg3ha fel response as Json file .. nfs al Klamn fel Post Request 
              Put . Batch .. Delete .. nfs al klam 
              al Data b2a whya btro7 mn App ll tany -> by using API's 
              fa al Api bysa3d al Apps ttklm m3 b3dha ayn kant no3ha (Ai model - desktop app - mobile app ) with Back-end APP  

              note : al Back-end is a web service hna .. not web app ..l2n al web app by return view 
                     lakn web service an ana b2dmlk 5dma zy api fa al Apps t2dr tklm b3dha mn 5lalo w ttransfer data behnom 
             */
            #endregion

            #region APi Project Structure 
            /*
              Look At First 6 min .. 

              - Project mfho4 Views l2nk m4 ht return Html View anta ht return Json file 
              - Connected Services 34an lw btklm ay 7aga External -> Database , External Api , Cloud 
              - momken tnzl fel Nuget Backages -> Swagger Extention 34na t test al apis lw m4 3ayz tnzl app .. bs a7na bnst5dm PostMan 
              - LunchSettings.Json -> 34an al protocoles aly bt3aml m3aha Http and Https 
              - AppSetting.json -> for External Configuration zy any aklm kza database provider aw btklm m3 payment get way aw cloud 
                                   b7ot ll 7gat de Configurations fel file da 
             
              - main program : feh service Container w awl ma ygy y build al app y3de 3la MiddleWares 
              - mfe4 file wwwroot 34an byb2a feh al Assets .. al files aly leha 3llaka bel Css Html Image 
             */
            #endregion

            #region Api Access Types 
            /*
             - Open Api's (Public) :  
             lw anta 48a 3la Application 3ayz t3rd feh data bta3t kol a5bar al Kora .. fa 34an t access 3la al data de
             al 4rka aly 3ndha al Data de byb2a 3ndha apis tgib al Data de wtst5dmha 3ndk fel application .. fa byb2a 3ndk al access lda 
             l2no most7il t3od t3ml al Data de mn al awl for ex: search google (Football api free)

             mlsn brdo an al app bta3k ykon gwah paypal ll df3 .. 4rkt paypal nfsha bt3mlk api as service ll app bta3k 
             34an t2dr tst5dmo w tdf3 w ysm3 fel bank .. wnta tb3n m4 ht3rf t3ml da lw7dk l2nk already m4 mo4trk m3 bank yt3aml m3 al app bta3k 
             fa paypal btdik api y3mlk al 4o8l da w tdf3 anta 7sab al api da 

            internal Api's (Private) : 
            5as bel 4rkat aktr .. ank 3aml api's for al 4rka bs mynf34 ytl3 bra server al 4rka 
             */
            #endregion

            #region SOAP API and GraphQL

            #region intro
            /*
                 feh 3 a4kal bys3done any atl3 apis yb3t data whoma : 
                 Restful , SOAP , GraphQL
                */
            #endregion

            #region SOAP API (A2l ahmya)
            /*
              hwa protocol (y3ne tri2t 7war ben application wel tany)
              al apis de btb3t data .. wel Data de btkon mt5zna 3la 4kl XML 
              Xml de 4bh HTML .. hya 3obara 3n tags <> bs al tags de bt3br 3n al data bta3te 
              for Exampel : 
            <Proudact>
            <id>
            10
            </id>
     
            <name>
            youssab
            </name>
            </Proudact>
            fa al Api da bygele fel request as XML w ana brg3o brdo fel response 3la hy2t Xml 
            note : al Soap api hwa aktr no3 secure fel apis l2no asln protocol fa byb2a mostly used in banking aw mo2ssat 7komya wel 7gat de 
            mo4klo ano mo3kt fel t3amol 4wya fel request and response 
             */
            #endregion

            #region GraphQL
            /*
              FaceBook hya aly 3amla al Api da l2n kan 3ndha mo4kla -> (Over Fetching): 
              fel awl al front end yb3t request ll back -> 3ayz al id and name of cirten proudact 
              fa al back kan y7drlo al APi feha al data de wyb3tha fel response 
              b3d 4wya al Busniss requirment yt8ir wyb2a 3ayz kman fel request al price of proudact 
              fa al developer kan y8ir fel Controller wel repo wel service 34an yb3t api b 4kl al data al gdid 
              fa de kant mo4kla asmha Over Fetching

              al 7l anna nde al user EndPoint (Action) wa7da asmha -> GetProudact 
              fa al Front end ytlob fel request aly hwa 3ayzo (id ,name) bs .. fa al request ywsl ll EndPoint bta3te 
              btkon gwaha kol 7aga t5os al Proudact .. bs t select mnha al Id , Name w tb3tholk fel response 
              b3dha b yomen tlbt f request tany al price ? -> al graphQl api yro7 ygblk al data mn nfs al Endpoint 
              wyrg3holk b4klo al gdid fel response 
            note : al t3aml ray7 gy fel request and response byb2a Json file 

            fa mezto ank b single Request t2dr t pull al Data mn aktr mn Resource 
            byost5dm kman fel non relational data bases any agib m3lomat mn Kza table mfe4 realtion benhom asln y3ne mfe4 include() 
              
             */
            #endregion

            #endregion

            #region Restful Api
            /*
              Restful api de btt3aml m3 Endpoints 
              endponit de btbi3t al 7al btb2a 3obara 3n URL 
              al End Point de m4 Action gwa Controller .. bl hya al URL aly btwdek 3la Action gwa Controller .. y3ne eh
              y3ne gylk fel request Get Request bel Url da -> Http/Gym/Member .. fa al Endpoint de htwdine 3la Action gwa al Controller no3ha Get 
              fa aly bywslne ll Action aly hya Function hwa al End Point nfso 
              w feh meza 7lwa Fel Endpoint : 
              An bnfs al Endpoint momkn tkon 4yla Kza URL bmo5tlf al Requests 
              y3ne url for Get .. ywdek 3la Action no3ha Get 
              w fnfs la EndPoint URL Post -> Action Post ..whkza 
            
              fa ana btf2 m3 al Front-end developer 3la 3dd al EndPoints aly bena fel 4o8l 
              y3ne momken a3ml One Endpoint tkon feha Delete , update , Create , Get 3ady 

              fa aly byb2a dayr : Front yb3tle request url (Get - Post - Put - delete) 
              wna a5od al request anfzo w ab3tlo data fel response as Json file .. w momken arg3lo ok() response msln lw al request no3o post fa hsave 7aga 3nde w m4 modtr arg3 json file 

              fa al Restful api hwa byt3aml m3 Endpoints aly hya 3obara 3n Url btwdene 3la Action mo3yn f Contoller 
              w kman al url da byb2a feh no3 al Request (Get - Post - Put - delete) 
              w brg3 Json file fel response b3d ma bst3bl al URL Request .. w al restful api hwa al 4o8l bnsbt 95% 
             */

            #region Test Restful Api 
            /*
             1 - make Class asmo proudact .. wna 3ayz arg3 fel response one proudact in json file a3ml eh? 
             2 - in Controller -> make (Api Controller) -> ProudactController 
                 gwa al Api Controller (al mo5tlf 3n al MVC Controller) .. 
                 ProudactController : ControllerBase -> m4 bwrs mn al Controller al 3ady 34an y4il al View Support l2ne m4 m7tago fel api 
                 [Route("api/[controller]")] -> Defult Route l Endpoint 
                 fel MVC kan fel Main Program.cs kan feh Configuration 5as bel routing an al Defult route kan -> Controller/Action 
                 dlw2t fel Api mb2a4 feh al Configuration route da fel Main Program l2n al End Point al w7da momken t4il aktr mn Action 
                 fa b2a feh route wa7d ll Endpint api/[controller] -> api/proudact 

                 [ApiController] -> 34an ProudactController yktsb behaviors al Api Controller aly mn meztha an lma y7sl model binding m4 m7tag adwr fel 5 amakn hwa gy mnen zy mkan fel MVC bl hwa bydwr 3leh w bygibo Automatic (at4r7t fel Pre Mvc)
              
              3 - a3ml al Action aly gwa al Controller bs a7dd al Type bta3ha -> [HttpGet] 
                  w3mlha al Implemntation 
             
              eh aly hy7sl ? 
              fel url lma ab3t request ll back end -> Get/Api/Proudact 
              fa Api/Proudact -> hy5o4 gwa al Enpoint aly gwa la Controller .. 
              hdwr f ahne Action gwa al Controller -> 7aga no3ha Get .. fa ynfz al Action bta3te aly 3mltha --> GetProudact() 
              trg3le Json Response .. aly hya Proudact id = 10 , name = chai 

              4 - Run 
              5 - Post man -> dos new -> Http -> a5tar no3 al Action aly ray7lha (Get) -> army al Path aly tl3lk lma 3mlt run (https://localhost:7014) -> kmlo : https://localhost:7014/api/proudact 34an a5o4 3la al Endpoint aly gwa al Controller .. w hwa b2a ydwr 3la al Action aly no3o Get
                 hl2ih nfz al Action aly asmha GetProudact() w rg3le Json mnha 
            ===================================================================================================
            tb get 3mlt Action tanya asmha GetProudactById() no3ha -> [HTTPGet]
            lw get 3mlt run w rmet fel post man al url hwa hwa -> https://localhost:7014/api/proudact
            s3tha htgblk error l2n anta 3ndk kda al Endpoint 3ndha two Actions bnfs al no3 -> [HttpGet] fa hwa m4 3arf ynfz anhe Action fehom
            fa al 7l : 
            y2ma a8ir al type wa7da fehom -> [HttpPost] 
            y3ma azwd Segment lwa7da fehom zy kda ->  [HttpGet("Hamada")]
            fa al Url 34an awsl ll Get Action de bdl ma kan kda  https://localhost:7014/api/proudact ->  https://localhost:7014/api/proudact/Hamada 

            note : al two actions no3hom get fa fel post man b5tar get .. b3d kda brme al url .. bs 34an y3rf ywsl l anhe w7da fehom tlma al atnen get -> 7tet segment zyada 34an yfr2

            note : al 3alm al 5arge byt3aml m3 Endpoint (URL) bytb3t wna mn 5lal al URL da bro7 3la controller bta3 al Endpoint de w bdwr 3la al Action al monsba aly gwa la Endpoint de 
             */
            #endregion

            #endregion

            #region Onion Architecture 

            #region Problem
            /*
                  fel MVC ast5dmna N-Tier archeticture w kano 3 layers (PL , DAL , BLL) 
                  kont bst5dm Database wa7da  
                  kman fel BLL kont bst5dm Service w kant btndh mn gwaha 3la UnitOfWork 34an twsl ll Repository wmno ll queries 34an agib al data
                  fa al repo kant tbne al Query w trg3 .. btrg3 eh b2a ?? 
                  kont brg3 object mn al data lma kont bst5dm first or defult aw al 7gat aly ast5dmnaha -> wel data onject de kant btst5dmha al service bta3te
                  tb afrd lw fel repo da bdl ma arg3 (data object) = arg3 (IQuarable) y3ne btrg3 Query .. y3ne .where() msln 
                  da m3nah an al service de gtlha al Query w an al service de htktb query gwaha 

                  y3ne dlw2t brg3lk abdl al Data object -> IQuerable.FristOrDefult() .. 
                  htgib awl item , lakn al FristOrDefult() ht5li al Excution bta3t al Query y7sl fel Service = w da 8lt kbir 

                  l2n lw 2oltle al Data base de Sql Server -> wnta get 8irtha f yom l mongo 
                  da m3nah ank modtr t5o4 mot3md gwa al Service w t3dl kol al codes aly 3amlha bel Sql Server into Mongo 

                  fa da kan 3ib al N-tier archetecture , fa a7na 3ayzen Arch. ykon more Scalable b7is a8ir al provider of Database 
                  bra7te asln mn 8ir ma adtr a3dl f Code al service 
                  fa a7na fel Project da hnklm 2 database 8ir al Cashing (data m3molha save fel memory) .. 8ir any hklm m3 external service zy payment getway 
                  w external resources ktir .. fa scale al Ntier m7dod ll project al so8ira aly leha one database provider 

                 */
            #endregion

            #region Onion Architecture 
            /*
              fkrt al basala an al 24ra lma tt8ir albha my7slho4 7aga 
              w hbne bel m3marya de l tnw3 al resources aly al m4ro3 bta3y hyt3aml m3aha (External services - kza Database provider)
              
             hnbd2 bel Alb (Core) => 2 Layers : 
             layer 1 -> Domain => gwah bussnis mn 7is al models bta3to (Proudact - prand -  customers) + DB Contract => al interfaces aly btst3mlha fel Debendancy Injection bta3t al Databases .. aly feha al Signitures ex : (IGenericRepo) gwah (GetAll - GetById - Add -Ubdate-Delete) not implemntation 
             layer 2 -> Application => gwah al Services aly al Business 2aym 3leha (intrerface + implemnt al service) kman hyb2a feha (Dto's) (AutoMapper)
             w a7na 3arfen an Layer 2 debend on layer 1 (Application must yklm al Domain) .. l2n al Services btst3ml Signature bta3t al Repositorty gwaha 34an tt3aml m3 al data aly fel database bta3tk .. note : kda al service m4 4ayfa ana bklm database eh (sql - mongo ..) hwa by implemnt al interface bs (IGenericRepo or IUnitOfWork) whna at7lt mo4klt al N-tier 

            b3d kda al Layers al 5argya : 
            Layer 3 -> InfraStructure => al Plugens (y3ne 7aga btt8ir) .. 3obara 3n ma y5os al Database l2ne b8ir mn provider l brovider 3ady 
                       fa gwah (Context) (Configurations) (Data Seeding) (External Services payments Cashing) w kol ma y5os al t3amol m3 al External Provider 
                       w fel layer de hykon feh al Implemnt bta3 al Contract of data base aly fel domain layer (wel service m4 bt4of al Implemnt da hya bt4of bs al Interface bta3 al repo.. da bydeny flexability any a8ir fel providers b3d kda bra7te al servces m4 htt2sr)
                      
            Layer 4 -> Presentation layer (APi Layer) => al api bta3e aly feh al API Controllers aly gwah endpoints mgm3a kza action gwaha
             */
            #endregion

            #endregion

            #region Project Archeticture 
            /*
              inner Layers (Class Liberary) -> Domain Layer - Application Layer 
              Outer Layer (Plugins) -> Infrastructure Layer - Api Layer 

              Dependancies Btween Layers : 
              Domain Layer :  
              aly 4ayfo hykon Application Layer 
              
              infraStructure Layer : 
              htkon 4ayfa al Application Layer fa htkon 4yfa al Domain layer Kman 

              Api Layer : 
              Hykon 4ayf al Infrastructure layer fa bltaly hykon 4ayf kol al layers al tanya 

              yb2a : 
              Domain -> Nothing 
              Application -> Domain 
              Infrastructure -> Domain , Application 
              Api -> Domain , Application , InfraStructure 
             */

            #region How To Implemnt This Layers in Application Project ? 
            /*
              1 - in solution -> right Click -> Add -> NewPorject -> Class Liberary -> Ecommerce.Domain (and Delete their Class)
              2 -  in solution -> right Click -> Add -> NewPorject -> Class Liberary -> Ecommerce.Application (and Delete their Class)
              3 -  in solution -> right Click -> Add -> NewPorject -> Class Liberary -> Ecommerce.Infrastructure (and Delete their Class)
              
              4 - Add Refrances : 
                  Application -> Reight Click -> Add Refferance -> t4of al Domain 
                  Infrastructure -> Reight Click -> Add Refferance -> t4of al Application 
                  E-CommerceSession01 (API) -> Reight Click -> Add Refferance -> t4of al InfraStructuer  
             */
            #endregion

            #endregion

            #region Proudact Module 
            /*
              Da awl Model fel System bta3na (al montgat b4kl 3am ) : 
              eh al EndPoints aly ht3aml beha fel Module da ? 
             */
            #region Proudact Module EndPoints 
            /*
              kolha 7gat ll 3rd fkt wlys ll t5zin (no post)
              Get -> api/Proudcats -> To Get All Proudacts .. List<Proudacts>
              Get -> api/Proudcats/{id} -> Get Proudact by id 
              Get -> api/proudcats/brands -> return al 4rka al Mosn3a ll montag da
              Get -> api/proudacts/types -> return no3 al proudact nfso eh 
             */
            #endregion

            #region Proudact Entity 
            /*
              we will make 3 tables : 
              proudact , proudactType , proudactBrand 
              1 proudact -> m proudactType
              1 proudact -> m proudactBrand
            so proudact have fk of (proudactType , proudactBrand)
             */
            #endregion

            #region Steps in project 
            /*
              1- Create new Folder in Domain layer -> Entites
              2 - Create new Folder in Domain layer -> Common (34an a3ml gwah class al parent aly ba2i al Classes htwrs mno)
                  3mlt BaseType .. Generic Class feh al Id bs (da aly htwrso ba2i al Entites) .. w 5lito Generic 34an al Id type ben al Entites bta3te hyt8ir mra int mra string .. 

              3 - create New Folder in Entites folder -> Proudcats 
              4 - create inside it Class -> ProudactBrand 
              5 - create inside it Class -> ProudactType 
              6 - create inside it Class -> Proudact
             */
            #endregion

            #endregion

            #region Store Context & Migrations 
            /*
              hnghz al Context fel InfraStructre .. w de al layer aly htt3aml m3 al Provider 
              fa : 
              1 - make new folder in Infrastructure Layer -> Data 
                  gwah Class -> Context and implemnt it 
              note : in ctor of StoreDbContext .. hghz object mn al Dbcontext l2no hyb2a mb3otle mn bra 
                     fa hro7 3nd al AppSetting.json h3ml al Connection string gwah 

              na2s kda a3ml Migrations bs feh 7aga : 
              34an t3ml migrations fel MVC kan lazem tnzl al package Tools .. 
              fa ana hro7 anzl al Package de gwa al Infrastructure layer l2n hya aly feha al Context 
              2lk lw 3mlt kda .. w ft7t al Package manger w 3mlt mogration hydek error .. leh ? 

              l2n al tools gwa al InfraStructure layer m4 3arfa t4of al Connection string bta3 al Database 
              34an t3ml al migration bta3ha .. (da fel api project bs)
              
             fa kan al 7l any bdl ma anzl al pakage tools fel infrastructure layer = hnzlha fel Api layer 3ltol 
             l2n al layer de feha al Appsetting.json aly feh al Connection string bta3e fa t2ra mno 3ltol 
             w t3ml migration mn al manger Console 3ady 

              2 - install tools backage inside api layer (E-Commerce Session01)
             

              3 - inside Data Folder -> Make Configurations folder 
              4 - make Class inside Configurations folder 

              5 - open Console Package Manger to add migration 
                  note : update database de ana 3ayz a3mlha awl lma ados run bel DataSeeding not by Console Package Manger
                 
                   hytl3le error l2ne al mfrod a5l2 object mn al Context bta3e w armeh fel Ctor bta3 al DbContext bta3e
              6 - make object from Context in DI container 
               
                 builder.Services.AddDbContext<StoreDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("StoreDbConnection"));
            });

              7 - agr3 ll Package manger (w lazem to2f 3la al infrastructuer layer 34an fhea al Context bta3k) 
                  w t3ml Add Migrations 
             */
            #endregion

            #endregion

            #region Session02

            #region Proudact Data Seed 

            #region Json Folder 
            /*
                  ana 3ndy Json Folder gwah 3 files of Json gwahom data 3n 
                  1 - proudactType 
                  2 - ProudactBrand 
                  3 - Proudcat 
                  wlazem fel Seeding abd2 b proudactType and ProudactBrand l2nhom as fk inside al Proudcat table 

                fa awl 7aga 3mltha hwa nay 7tet al Folder da gwa al path da : 
                D:\RouteTasks\API\Session01\E-CommerceSess01\E-CommerceSess01\bin\Debug\net8.0 
                gwa al Bin folder 
                tb leh ? = 34an at7km fel Url aly htst5dmo (more secure) .. bdl ma kont b7oto fel WWWroot w ay 7d y2dr y acess 3leh 


                 */
            #endregion

            /*
              2olna an al Domain Layer gwaha al Contracts al 32od .. 
              hya aly feha al Interfaces and Signtures aly dorha anha tt3aml m3 Databases ayn kan no3ha 

              fa ana h3ml fel Domain Layer : 
              1 - new folder -> Contracts 
              2 - gwah interface -> IDataSeeder 
            b3d kda hkon 3ayz a3ml Class y implemnt al Interface da hdfo : 
            y3ml Seed 7sb al Path aly ana h7tholo 
             
              3 - in InfraStructure layer : (l2n de al Layer aly btt3aml b2a m3 al Database) .. wna 3ayz a3ml Implemntation 
                  - make folder inside infrastructure -> Seeding Folder 
                  - make Class inside this folder -> Catalog DataSeeder 
                    leh bganb any a implemnt al interface -> 34an lw 3ayz a seed ay 7aga tanya 5asa bel Context bta3k t3mlo hna 
               
                 al Class da hy7tag : yt3aml m3 al Context w lw 3ayz t log al Errors htst3ml ILogger 
                 fa h3ml Kda bel Debendancy Injection 

               4 - b3d ma 3mlt Implemntation folder al CatalogeDataSeeder w 4r7t gwah kol 7aga .. 
                   h3ml class for Services for Infrastractuer layer 
                   add calss -> InfrastrucrureServicesRegistrations .. w 4r7t leh gwa al CatalogeDataSeeder brdo 
             */

            #endregion

            #region Program Extention
            /*
              al Extention da b3d ma 7drt al data bta3te aly h3mlha Seeding 
              hy3ml Migrate ll data de fel Database 

              fa hagy f Api Layer (ECommerceSession01) : 
              - make Folder -> Extentions
              - make inside it Class -> ProgramExtentions w implemnt gwha function MigrateAndSeedAsync()
                wziftha t migrate al data then seed it in Database 

              - hro7 3nd al Main Program anady 3la al Function de -> await app.MigrateAndSeedAsync();
              
              - Run Application 
             */
            #endregion

            #region Generic Repository & Unit Of Work 
            /*
              al Frka any H3ml GenericRepository 
              w UnitOfWork gwaha Function GetRepo() -> aly bt generate lya repositories 

              steps : 
              inside Domain Layer : 
              inside Contracts Folder -> Make Interface (IGenericRepository) 
              
              in InfraStructure Layer : 
              h implemnt al contract aly kan fel Domaim (IGenericRepository)
              make Folder -> Repositories
              make Class GenericRepository 
              w anday gwah bel Debendancy Injection 3la al Context fel Ctor bta3o 

              in Domain Layer : 
              h3ml b2a al Unit Of work interface .. as Contract .. Domain -> Contract Folder -> Make Interface 
              w b3dden a3mlo Implemnt in Infrastructure Layer 
              InfraStructure -> Repositories -> make UnitOfWork Class to Implemnt 
              w 7ot gwah bel DI object of Context 

              b3d ma 3mlt al UnitOfWork .. ro7 3la al Infrastructure Layer 
             in  InfrastrucrureServicesRegistrations -> ghz object mn al UnitOf work da gwah 
            -> services.AddScoped<IUnitOfWork, UnitOfWork>();

             yb2a ana 3nde unit of work : 
             create new Generic repos
             Save Changes () 
             gwah kol al Repos bta3te aly bt3aml mn 5lalha m3 al Database 
             */
            #endregion

            #region DTO's
            /*
              hna hnbd2 n3ml al Services bta3t al Proudacts  
              w tlma hn4t8l Services = Application layer 
              tb goz2 al Services bnm4eh azay k Sequance yt3ml b4kl kwis y3ne k 4o8l ? 

              => abd2 bel 7aga aly htt3rd al awl (DTO's = VeiwModels)
                  DTO -> is Data Transfare object .. y3ne object hdfo ano yn2l data .. mn al Database ll json bta3k aly htrg3o fel response 
                  y3ne fel Api Project lw 3ayz ab3t 7aga al Front-end y4ofha htkon mb3ota f 4kl Dto w trg3lo k json fel response 

             steps : 
             - in application folder -> new Folder -> Dto's
             - make inside it another folder -> Proudacts 
             - make inside Proudacts folder -> Class -> ProudactDto 

             summary : 
             ana b3ml Dto 34an da 4kl al Data aly hykon rag3 ll Front-end 
             bs hyb2a rag3 k json fel response .. bs al json da y7ml 4kl al data aly ana krrt anha tzhr ll front end
             */
            #endregion

            #region AutoMapper Implemntation 
            /*
              tlma 3mlt al Types aly rag3a fel response .. yb2a kml 3la al Types de wa3mlha mapping bel Auto mapper 
              w de tb2a tany 5atwa fel Services 

              steps : 
              1- in Application Layer -> Nuget backages -> AutoMapper Dawenload (Last version)
              2 - make Profiles Folder 
              3 - make Class inside it -> ProudactProfile bywrs mn : Profile 
                  w gwa al Class fle Ctor bta3o a3ml al Maps aly 3ayzha

              4 - ghz al DI object bta3 al Mapper da 34an ast5dmo 
                  ana dlw2t fel Application Layer .. fa h3ml Services 5asa bel Application layer ..
                  zy ma 3mlt fel Infrastracture layer 
                  y3ne h3ml Class wel Class da hykon gwah kol al services aly bttktb fel Main Program fel DI Container 
                  (bs al 5asa bel Application layer bs) .. w da 34an mz7m4 al donya fel DI Container in Main Program 

                 y3ne : - right click on Application layer -> make class -> ApplicationServicesRegister 

               (yb2a ana kda 3mlt lkol project layer -> registration Services Function)

              5 - hro7 3la al main program anade 3la al function aly gwa Class da as Extention method inside DI Container 
                  => builder.Services.AddApplicationServices();
             */
            #endregion

            #region Result Pattern Implementation
            /*
              b3d ma zbtna 4kl al Type aly rag3 w 3mlnalo kman mapping bel AutoMapper 
              hnsbt 4kl al Result aly hyb2a tal3a mn al Services aly h3mlha b2a b7is al front yb2a fahm al result aly gyalo fel resopne ok wla faild wla not found wla eh 
            .. w de htb2a talt step wna b3ml al services 
            
            septs : 
            1 - Create folder in Application Layer -> Common
            2 - make Enum -> ErrorTypes inside it 
                - fel Enum da ana bgm3 kol anwa3 al Errors aly momken tkon 5rgaly mn al Service in Response zy any b3ml CRUD opertaions 8lt aw ay 7aga tl3aly mn al Service 8lt
                 fa momken al Service tkon mtl3a one error .. momken array of Errors 
              
            3 - in Common Folder -> make class -> Error (Record) and Implemnt inside it all Error Functions (from ErrorType)

            4 - make Result Class inside Common Folder 
                34an agm3 feh el Error Functions aly 3mltha f Error Record Class (f7alt lw feh errors rg3aly)

              y3ne ana hst5dm Result Class da gwah Functions al 5asa bel errors + 7gat tanya leha 3laka bel Response aly rag3 
              34an b3d kda al Services wna b3mlha t return (Result Class) 
              aly hwa already feh kol 7aga t5os al response aly rag3 (Errors or 7gat tanya leha 3laka bel Resposne)
              (4r7t al Result Class kolo gwah)
             */
            #endregion

            #region Proudcts Services 
            /*
              b3d ma 3mlt al Dto -> Mapping -> Result Pattern -> h3ml b2a al Services w aghzha wb2a kda 5lst al Cycle 
              bta3t al Services 5als : 

              Steps : 
              in Application Layer -> Add new Folder -> Contracts (al 5asa bel Services )
              - make interface for proudact Services -> IProudactServices (feh al 4 functions bto3e)
              - make folder in application alayer for implemnt al services interface -> Services 
                w gwah h3ml Class asmo ProudactServices w a3ml Implemnt ll 4 Functions 
              
              - fel a5r aro7 fel Application Layer -> ApplicationServicesRegister (aly feha al Services al 5asa bel Application Layer bdl ma aktbha fel DI Conatainer in main program)
                = hghz bs al Object bta3 al Service da 34an b3d kda hst5dmo bel Debndancy injection fel Controller 
              =>  services.AddScoped<IProudactServices, ProudactServices>();
             */
            #endregion

            #region Base & Proudact Controller 
            /*
              b3d ma 5lasna al Services hbd2 a3ml al Controllers aly httl3le al EndPoints bta3te .. 

              steps : 
              1 - in Api Layer (ECommerce Session01) -> make Folder -> Controllers 
              2 - h add new Controller (api) -> ProudactController

              3 - h3ml Add Controller (api) tany -> ApiBaseController leh ? 
                  34an lma a3ml kza Controller fa feh 7gat htb2a mtkrra fehom .. fa bdl ma akrrha  
                  aktbha mra wa7da fel ApiBaseController da
              b3d kda hbdl ->  public class ProudactController : ControllerBase 
                           to  public class ProudactController : ApiBaseController
              wms7 fel ProudactController : 
                [Route("api/[controller]")]
                [ApiController]
             l2nhom mwgoden fel ApiBaseController


             4- b3d kda hnsbt Return ll Endpoints b4kl 3am aly htkon f kza Controller 3nde 
              zy ma sbt al return bta3 al Services kda bel Result Pattern .. h3ml al pattern da fel ApiBaseController aly 3mlto
             
             */
            #endregion

            #region Testing The Proudact Controller 
            /*
              A7na hnst5dm al Post Man for Testing Endpoints .. 
              steps : 
              - new -> Collection (b3ml Collection 5as bel Documentation aly hn3mlo) 
              - gwa al Collection -> Make new Folder w smeh session02 
              - gwa al Folder nfso -> Add new request -> smeha GetAllProudacts 
              
              - run al Application w fel CLR 5od al URL Copy w 7oto fel Postman 
              => https://localhost:7014 (w no3 al Actions is Get zy ma fel Controller l2ne h testhom)
              => https://localhost:7014/api/Proudact (zyada api/name of controller aly feh al Endponits aly 3ayz agrha)
              note : bel URL da hy5o4 3la awl endpoint 3ndy fel Controller ynfzha 
            wel Result 200Ok() .. w json feh kol al Proudcats aly 3nde fel Json 

            kda ana 3mlt Check 3la awl EndPoint aly bt3ml GetAllProudacts
            3ayz a3ml Check 3la al EndPoint aly by GetAllTypes 

            - make gwa al Folder -> new Request tany -> smeh GetAllTypes
            w3ed nfs al 5twat belzbt bs al URL => https://localhost:7014/api/Proudact/Types

            bs abl ma a3ml kda .. al URl da sabt wna m4 kol mara ha5do copy paste .. l2n al URL of Project Solution sabt m4 byt8ir mhma a3mlo new run 
            fa al 7l eh ? 
            
            - agy 3nd al Collection (aly gwah al folder bta3e) -> agib al Variables -> aktb gwah (BaseUrl) -> w 7ot al value bta3to https://localhost:7014
            
            fa hagy 3nd al Endpoint aly hya  GetAllTypes tany w hyb2a al URL bta3ha -> {{BaseUrl}}/api/Proudact/Types

            3ayz atest a5r 7aga -> EndPoint Get ALL Brands .. nfs al klam b2a belzbt 
            url -> {{BaseUrl}}/api/Proudact/Brands

            ============================================================================================================
            fel EndPoint -> Get Proudcat by Id .. ana h7ot url b id m4 mwgod for test : 
            eh aly by7sl b2a ? 
            1 - fel Controller inside Endpoint -> hyro7 ll service GetByIdAsync() 
            2 - al service htla2i an al proudact not found -> fa trg3 result of Fail() wyrg3 beha ll Endpoint aly fel Controller 
            3 - b3d kda hyrg3 Function al ToActionResult() wy5o4 gwaha 
            4 - hyla2i al proudact is not success -> fa yb3tne 3la function al Problem() .. w y7dd no3 al Problem belzbt (NotFound)
            5 - fa yrg3 ll Endpoint problem 3la hy2t object Result
            6 - fel 25r alEndpoint t return al Result 
            7 - yban fel Postman b2a object feh details 3n al Problem .. {title , status 404 , details , errors (code , description , type)}

            fel 25r ana 3mlt Collection -> gwah folder -> gwa la Folder feh al 4 endpoints bto3y 3mltelhom test 
            al klam da kolo asmo (Documentation)
             */
            #endregion 

            #endregion
        }
    }
}
