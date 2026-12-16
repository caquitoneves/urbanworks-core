// node Tools/generate-hud-profiles.mjs — regenerate the checked-in VectorImages after a catalog change.
import fs from 'node:fs'
const {profiles}=JSON.parse(fs.readFileSync('packs/usa/roads.json','utf8'))
for (const p of profiles) {
 // Compress width variation to keep narrow profiles legible in the quick bar.
 const w=14+34*Math.sqrt(Math.max(0,Math.min(1,(p.width-4)/34))),l=94-w;
 const pt=(x,y,h=0)=>[50+w*(x-.5)+l*(y-.5),28+.49*w*(x-.5)-.49*l*(y-.5)-h].map(v=>+v.toFixed(2)).join(',');
 let s='<svg width="100" height="58" viewBox="0 0 100 58" xmlns="http://www.w3.org/2000/svg">';
 function poly(c,...points){s+='<polygon points="'+points.join(' ')+'" fill="'+c+'"/>'}
 function line(c,k,...points){s+='<polyline points="'+points.join(' ')+'" fill="none" stroke="'+c+'" stroke-width="'+k+'"/>'}
 function slab(a,b,h,c,front,side){
  poly(side,pt(b,0,h),pt(b,1,h),pt(b,1,-3),pt(b,0,-3));
  poly(front,pt(a,0,h),pt(b,0,h),pt(b,0,-3),pt(a,0,-3));
  poly(c,pt(a,0,h),pt(b,0,h),pt(b,1,h),pt(a,1,h))
 }
 slab(0,1,0,'#515c66','#313c45','#20292f');
 let x=0;
 const kinds={Sidewalk:'#e4ded2',Median:'#8aa665',Verge:'#7b9961',BikeLane:'#549c83',Parking:'#76808a',TurnLane:'#636b73',Barrier:'#c1c8c7',BusLane:'#b76455',Shoulder:'#889098'};
 p.elements.forEach((e,k)=>{
  const a=x,b=x+=e.width/p.width,m=(a+b)/2,prev=p.elements[k-1],z=e.kind==='Barrier'?3.4:['Sidewalk','Verge','Median'].includes(e.kind)?1.4:0;
  if(e.kind==='TravelLane'){
   if(prev?.kind==='TravelLane'){
     if(e.direction!==prev.direction)line('#f2c579',.85,pt(a,0),pt(a,1));
     else for(let j=.04;j<.95;j+=.2)line('#f6f6ec',.68,pt(a,j),pt(a,j+.105))
   }
   if((b-a)*w>4.1){
     let d=e.direction==='Forward'?1:-1;
     let Y=.5+d*.065;
     line('#e7ecef',.8,pt(m,.5-d*.07),pt(m,Y));
     poly('#eef3f5',pt(m,Y+d*.045),pt(m-1.45/w,Y-d*.035),pt(m+1.45/w,Y-d*.035))
   }
  }else{
    slab(a,b,z,kinds[e.kind]||'#74797b',z?'#97988f':'#43494c',z?'#747b74':'#242b33');
    if(z) line('#f9f3e7',.55,pt(a,0,z),pt(a,1,z));
    if(e.kind==='Sidewalk')for(let y=.12;y<1;y+=.14)line('#a69e91',.36,pt(a,y,z),pt(b,y,z));
    if(e.kind==='Parking')for(let y=.1;y<1;y+=.25)line('#e0e4dd',.55,pt(a,y,z),pt(b,y,z));
    if(['BikeLane','Shoulder','BusLane','Median'].includes(e.kind))for(let j of [a,b])line('#f3f1e5',.55,pt(j,0,z),pt(j,1,z));
    if(['tree-lined-local','grand-boulevard'].includes(p.id)&&['Median','Verge'].includes(e.kind)){
      for(let y of [.28,.72]){
       const [cx,cy]=pt(m,y,z).split(',').map(Number);
       s+='<ellipse cx="'+(cx+2)+'" cy="'+cy+'" rx="4" ry="1.6" fill="#465c37"/><path d="M'+cx+' '+cy+'v-4" stroke="#817464"/><circle cx="'+cx+'" cy="'+(cy-5)+'" r="3.5" fill="#527341"/><circle cx="'+(cx-.8)+'" cy="'+(cy-6.4)+'" r="2.7" fill="#9fc275"/>'
      }
    }
  }

 });
 fs.writeFileSync('Assets/Urbanworks/Client/UI/Resources/Urbanworks/Profiles/'+p.id+'.svg',
    (s+'</svg>').replaceAll('><','>\n<')+'\n')
}
