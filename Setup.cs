using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Threading.Tasks;
using System.Reflection;
[assembly:AssemblyTitle("ClaudeNebula Setup")]
[assembly:AssemblyProduct("ClaudeNebula")]
[assembly:AssemblyVersion("1.1.0.0")]
class Setup : Form {
    const string version="1.1.0", app="ClaudeNebula", file="ClaudeNebula.exe";
    const string url="https://github.com/BagischandraK/ClaudeNebula/releases/download/v"+version+"/";
    const string runtime="56C7B0B022F64450CE222F26979C54AD5E5FEABF4ADEB74B7D7DC024F10BDF33", core="2BBCD4DB1E474A586D385E29D51858B5D3503564AE95A8D9537BD910614E1BAF";
    static string target=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs",app,version);
    Label status=new Label {Left=24, Top=86, Width=399, Height=52};
    ProgressBar bar=new ProgressBar {Left=24,Top=148,Width=392, Height=8};
    Button install=new Button {Text="Install",Left=304,Top=180,Width=112,Height=36};
    bool working;
    Setup(){
        Text=app+" Setup";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
        AutoScaleMode=AutoScaleMode.Dpi;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
        ClientSize=new Size(440,238);BackColor=Color.FromArgb(22,18,36);
        ForeColor=Color.White;Font=new Font("Segoe UI",10);
        Controls.Add(new PictureBox {Left=21,Top=21,Width=48,Height=48,Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom});
        Controls.Add(new Label {Left=77,Top=24,Width=340,Height=43,Text=app,Font=new Font("Segoe UI",21,FontStyle.Bold)});
        status.Text="Install for this Windows account. Downloads about 210 MB and creates a desktop shortcut.";
#if OFFLINE
        status.Text="Install for this Windows account with the included runtime and create a desktop shortcut.";
#endif
        install.BackColor=Color.FromArgb(113,64,179);install.FlatStyle=FlatStyle.Flat;
        Controls.AddRange(new Control[]{install,status,bar});
        FormClosing+=(s,e)=>{if(working)e.Cancel=true;};
        install.Click+=async(s,e)=>{
            working=true;install.Enabled=false;
            try{
                if(!File.Exists(Path.Combine(target,file))){
                    await Task.Run(()=>Extract(target,null));
                }
                var path=Path.Combine(target,file);
                dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                dynamic link=shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),app+".lnk"));
                link.TargetPath=path;link.WorkingDirectory=target;link.IconLocation=path+",0";link.Save();
                Process.Start(new ProcessStartInfo(path){WorkingDirectory=target});
                working=false;Close();
            } catch(Exception ex){
                working=false;install.Enabled=true;status.Text="Installation stopped. "+ex.Message;
            }
        };
        if(File.Exists(Path.Combine(target,file))){
            status.Text="ClaudeNebula is installed. Open it and restore the desktop shortcut.";install.Text="Open";
        }
    }
    void ShowState(string text,int percent){
        if(!IsHandleCreated)return;
        BeginInvoke((Action)(()=>{status.Text=text;bar.Value=percent;}));
    }
    void Fetch(string dir,string input,string name,string expected,int offset,int width){
        string zip=Path.Combine(dir,name);
#if OFFLINE
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using(var output=File.Open(zip,FileMode.CreateNew,FileAccess.Write)){
            stream.CopyTo(output);
        }
#else
        if(input!=null)File.Copy(Path.Combine(input,name),zip);
        else{
            var request=(HttpWebRequest)WebRequest.Create(url+name);
            request.UserAgent=app+"Setup/"+version;
            using(var response=(HttpWebResponse)request.GetResponse())
            using(var stream=response.GetResponseStream())
            using(var output=File.Open(zip,FileMode.CreateNew,FileAccess.Write)){
                if(response.ResponseUri.Scheme!="https")throw new Exception("Secure download unavailable.");
                byte[] buffer=new byte[131072];int read,last=-1;long total=0;
                while((read=stream.Read(buffer,0,buffer.Length))>0){
                    output.Write(buffer,0,read);total+=read;
                    if(total>400000000)throw new Exception("Unexpected package size.");
                    int progress=(int)Math.Min(100,total*100/Math.Max(1L,response.ContentLength));
                    if(progress!=last){ShowState("Downloading "+name+"   "+progress+"%",offset+progress*width/100);last=progress;}
                }
            }
        }
#endif
        ShowState("Verifying "+name+"…",offset+width);
        using(var sha=SHA256.Create())
        using(var inputStream=File.OpenRead(zip)){
            string actual=BitConverter.ToString(sha.ComputeHash(inputStream)).Replace("-","");
            if(!actual.Equals(expected,StringComparison.OrdinalIgnoreCase))throw new Exception("Download verification failed.");
        }
    }
    void Extract(string dest,string input){
        var parent=Path.GetDirectoryName(dest);Directory.CreateDirectory(parent);
        var stage=Path.Combine(parent,".install-"+Guid.NewGuid().ToString("N"));
        var files=Path.Combine(stage,"app"); Directory.CreateDirectory(files);
        try {
            Fetch(stage,input,"release.zip",core,0,8);
            Fetch(stage,input,"runtime.zip",runtime,8,79);
            ShowState("Installing the local runtime…",90);
            ZipFile.ExtractToDirectory(Path.Combine(stage,"runtime.zip"),files);
            ShowState("Installing ClaudeNebula…",97);
            ZipFile.ExtractToDirectory(Path.Combine(stage,"release.zip"),files);
            if(!File.Exists(Path.Combine(files,file)) || !File.Exists(Path.Combine(files,@".venv\Scripts\python.exe")))throw new Exception("Incomplete installation.");
            Directory.Move(files,dest);
            ShowState("Ready",100);
        } finally {if(Directory.Exists(stage))Directory.Delete(stage,true);}
    }
    [STAThread] static int Main(string[] args){
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        Application.EnableVisualStyles();
        using(var form=new Setup()){
            if(args.Length==1 && args[0]=="--verify"){
                try {
                    string dir=Path.GetDirectoryName(Application.ExecutablePath);
                    form.Extract(Path.Combine(dir,Path.GetFileNameWithoutExtension(Application.ExecutablePath)+"-verified"),dir);
                    return 0;
                }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
            }
            Application.Run(form);return 0;
        }
    }
}

