// node Tools/generate-hud-profiles.mjs — regenerate the checked-in VectorImages after a catalog change.
import fs from 'node:fs'
const {profiles}=JSON.parse(fs.readFileSync('packs/usa/roads.json','utf8'))
const colors={Sidewalk:'#dfd2bd',Median:'#79a475',TravelLane:'#475464',Shoulder:'#8393a0',BikeLane:'#36b098',
  Parking:'#6b7882',BusLane:'#b55a52',Barrier:'#e4ded4',TurnLane:'#52616d',Verge:'#619363'}
for(const p of profiles){
  let shapes=''
  const width=24+Math.min(16,p.width*.43), depth=63-width
  function point(u,v,z=0){
    return [(36+width*(u-.5)+depth*(v-.5)).toFixed(2),(23+width*.52*(u-.5)-depth*.52*(v-.5)-z).toFixed(2)].join(',')
  }
  function quad(fill,...points){shapes+='<polygon fill="'+fill+'" points="'+points.join(' ')+'"/>\n'}
  function strip(fill,left,right,start=0,end=1,z=0){
    quad(fill,point(left,start,z),point(right,start,z),point(right,end,z),point(left,end,z))
  }
  quad('#242b35',point(0,0),point(1,0),point(1,0,-3),point(0,0,-3))
  quad('#313e4c',point(1,0),point(1,1),point(1,1,-3),point(1,0,-3))
  let x=0
  for(const [i,b] of p.elements.entries()){
    const y=x+b.width/p.width,prev=p.elements[i-1]
    const h=b.kind==='Barrier'?3:['Sidewalk','Median','Verge'].includes(b.kind)?1:0
    strip(colors[b.kind]||'#889090',x,y,0,1,h)
    if(h){
      quad('#867e70',point(x,0),point(y,0),point(y,0,h),point(x,0,h))
      quad('#b2ad9f',point(y,0),point(y,1),point(y,1,h),point(y,0,h))
    }
    if(i>0){
      let w=.46/width
      if(b.kind==='TravelLane'&&prev.kind===b.kind&&b.direction===prev.direction){
        for(let j=0;j<4;j++)strip('#fcf5dc',x-w,x+w,j/4,j/4+.14)
      }else strip(b.direction&&prev.direction&&prev.direction!==b.direction?'#ffcb63':'#f4f0df',x-w,x+w,0,1,h)
    }
    if(b.kind==='TravelLane' && y-x>.115){
      const m=(x+y)*.5,sign=b.direction==='Backward'?-1:1
      quad('#e6edf3',point(m-.008,.42),point(m+.008,.42),point(m+.008,.58),point(m-.008,.58))
      shapes+='<polygon fill="#e6edf3" points="'+[point(m-.043,.52),point(m+.043,.52),point(m,.52+sign*.12)].join(' ')+'"/>\n'
    }
    x=y
  }
  fs.writeFileSync('Assets/Urbanworks/Client/UI/Resources/Urbanworks/Profiles/'+p.id+'.svg',
    '<svg xmlns="http://www.w3.org/2000/svg" width="72" height="44" viewBox="0 0 72 44">\n'+shapes+'</svg>\n')
}
