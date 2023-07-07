const player = new Plyr('.plyr__audio', {
    controls: ['play', 'progress', 'current-time', 'mute', 'volume'],
  });
  
  player.on('ready', () => {
    player.play();
  });