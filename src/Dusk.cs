using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// The sky grows with the window. Keep the lookout and moon anchored to the right.
static class Dusk {
    public static BitmapSource Draw(int width,int phase) {
        const int height=68;
        var pixels=new int[width*height];
        var random=new Random(420);
        Action<int,int,int> dot=(x,y,color)=>{
            if(x>=0 && y>=0 && x<width && y<height)pixels[y*width+x]=color;
        };
        int moon=width-Math.Min(143,width/4);
        int start=Math.Min(width/2,150);
        for(int y=0;y<height;y++){
            for(int x=0;x<width;x++){
                double distance=Math.Sqrt((x-moon)*(x-moon)*.18+(y-41)*(y-41));
                double strength=Math.Min(1,Math.Max(0,(x-start+55)/105.0));
                int shade=Blend(0x48437e,0x9581d8,Math.Min(1,y/39.0));
                shade=Blend(shade,0xff9c9e,Math.Max(0,1-distance/38));
                pixels[y*width+x]=Blend(0x272B49,shade,strength);
            }
        }
        for(int i=0;i<65;i++){
            int x=random.Next(start,width),y=random.Next(2,38);
            dot(x,y,i%3==0?0xffedd2:0xB4A9EA);
            if(i%12==0)for(int j=-1;j<=1;j++){dot(x+j,y,0xffeede);dot(x,y+j,0xffeede);}
        }
        for(int y=-12;y<=12;y++)for(int x=-12;x<=12;x++){
            if(x*x+y*y>152)continue;
            int lit=phase<0 || y>=12-phase?0xffdfac:0x8272bc;
            dot(moon+x,24+y,x*x+y*y>129?0xffca94:lit);
        }
        for(int i=0;i<20;i++){
            int x=random.Next(start,width),y=random.Next(23,45),n=random.Next(5,26);
            for(int j=0;j<n;j++){
                dot(x+j,y,0xE596AE);
                if(j>n/3&&j<n-3)dot(x+j,y-1,0xE596AE);
            }
        }
        // Layered ridges and the reflection across the lake.
        for(int x=0;x<width;x++){
            int offset=width-x;
            double edge=Math.Max(0,1-(double)x/start);
            int high=(int)(39+5*Math.Sin(offset*.068)+3*Math.Sin(offset*.133)+random.Next(2)+30*edge);
            int low=(int)(47+4*Math.Cos(offset*.092)+2*Math.Sin(offset*.24)+random.Next(2)+26*edge);
            for(int y=high;y<height;y++)dot(x,y,0x7462AC);
            for(int y=low;y<height;y++)dot(x,y,0x4D477E);
            for(int y=53;y<height;y++){
                int c=0x655D9A;
                if(Math.Abs(x-moon)<random.Next(2,17) && y%3!=0)c=y<60?0xFFBD99:0xD98FAE;
                if(random.Next(8)==0)c=0x9481BF;
                if(x>start)dot(x,y,c);
            }
        }
        for(int x=0;x<width;x++){
            int fromMoon=Math.Abs(x-moon);
            int ground=58+(int)(3*Math.Cos(x*.048))-Math.Min(9,fromMoon/9);
            for(int y=ground;y<height;y++)if(fromMoon>18+(y-52)*3)dot(x,y,0x34335B);
            int coast=64-Math.Min(10,fromMoon/14)+(int)(2*Math.Sin(x*.09));
            if(x<start)coast=64-(int)(x*6.0/start);
            coast=Math.Max(coast,68-Math.Max(0,(fromMoon-57)/3));
            for(int y=coast;y<height;y++)dot(x,y,0x191C35);
            if(x>start-13 && coast<68 && random.Next(7)==0){
                int h=random.Next(5,19)+(x>width-30?10:0);
                for(int j=0;j<h;j++){
                    int span=j>h-3?0:(int)(j*.22)+(j%5)/2;
                    for(int dx=-Math.Max(0,span);dx<=Math.Max(0,span);dx++)dot(x+dx,coast-h+j,0x191C35);
                }
            }
        }
        int tower=width-(width<248?16:54);
        for(int y=30;y<61;y++){
            int n=y<34?y-29:y<37?y-27:y<45?7:y<47?10:5;
            for(int j=-n;j<=n;j++){
                if(y>46 && Math.Abs(j)<4 && Math.Abs(j)!=Math.Abs(y%9-4))continue;
                dot(tower+j,y,y>=39&&y<43&&j%4!=0?0xffca94:0x191C35);
            }
        }
        for(int y=23;y<=30;y++)dot(tower,y,0x191C35);
        for(int i=1;i<9;i++)for(int j=0;j<4;j++)dot(tower+i,23+j+i/5,0xff9f9b);
        for(int y=0;y<height;y++)for(int x=0;x<start;x++){
            double shade=Math.Min(1,(start-x)/30.0)*Math.Min(1,Math.Max(0,(60-y)/11.0));
            pixels[y*width+x]=Blend(pixels[y*width+x],0x272B49,shade);
        }
        return BitmapSource.Create(width,height,96,96,PixelFormats.Bgr32,null,pixels,width*4);
    }
    static int Blend(int a,int b,double f){
        int color=0;
        for(int i=0;i<24;i+=8)color|=(int)(((a>>i)&255)*(1-f)+((b>>i)&255)*f)<<i;
        return color;
    }
}
