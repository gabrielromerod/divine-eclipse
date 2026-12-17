import { useEffect, useRef } from 'react';
import * as d3 from 'd3';
import { ARMOR, armorDurability } from '../../data/gameData';
import { USDC } from '../../utils/money';

const WIDTH = 480;
const HEIGHT = 260;
const MARGIN = { top: 18, right: 18, bottom: 40, left: 46 };
const INNER_W = WIDTH - MARGIN.left - MARGIN.right;
const INNER_H = HEIGHT - MARGIN.top - MARGIN.bottom;
const X = d3.scaleLinear().domain([0, ARMOR.hardCap]).range([0, INNER_W]);
const Y = d3.scaleLinear().domain([90, 270]).range([INNER_H, 0]);
const CURVE = d3.range(0, ARMOR.hardCap + 0.01, 0.25).map((usd) => ({ usd, durability: armorDurability(Math.round(usd * USDC)) }));
/** Lo que costaría un juego donde la durabilidad crece en línea recta con el dinero. */
const linear = (usd) => 100 + (usd / ARMOR.hardCap) * (armorDurability(ARMOR.hardCap * USDC) - 100) * 2.2;

function drawStatic(svgEl) {
  const svg = d3.select(svgEl).attr('viewBox', `0 0 ${WIDTH} ${HEIGHT}`);
  svg.selectAll('*').remove();
  const g = svg.append('g').attr('transform', `translate(${MARGIN.left},${MARGIN.top})`);

  g.append('g')
    .attr('opacity', 0.12)
    .call(d3.axisLeft(Y).ticks(4).tickSize(-INNER_W).tickFormat(''))
    .call((a) => a.select('.domain').remove());
  g.append('g').attr('transform', `translate(0,${INNER_H})`).attr('color', '#94A3B8').call(d3.axisBottom(X).ticks(5).tickFormat((d) => `$${d}`));
  g.append('g').attr('color', '#94A3B8').call(d3.axisLeft(Y).ticks(4));
  g.append('text').attr('x', INNER_W / 2).attr('y', INNER_H + 34).attr('fill', '#94A3B8').attr('font-size', 11).attr('text-anchor', 'middle').text('Armadura apostada (USDC)');
  g.append('text').attr('x', -INNER_H / 2).attr('y', -34).attr('transform', 'rotate(-90)').attr('fill', '#94A3B8').attr('font-size', 11).attr('text-anchor', 'middle').text('Durabilidad');

  g.append('path')
    .datum(CURVE)
    .attr('fill', 'none')
    .attr('stroke', '#B91C1C')
    .attr('stroke-width', 2)
    .attr('stroke-dasharray', '6,4')
    .attr('d', d3.line().x((d) => X(d.usd)).y((d) => Y(Math.min(270, linear(d.usd)))));
  g.append('path').datum(CURVE).attr('fill', 'rgba(234,179,8,0.14)').attr('d', d3.area().x((d) => X(d.usd)).y0(INNER_H).y1((d) => Y(d.durability)));
  g.append('path').datum(CURVE).attr('fill', 'none').attr('stroke', '#EAB308').attr('stroke-width', 3).attr('d', d3.line().x((d) => X(d.usd)).y((d) => Y(d.durability)));

  g.append('line').attr('x1', X(ARMOR.maxStake)).attr('x2', X(ARMOR.maxStake)).attr('y1', 0).attr('y2', INNER_H).attr('stroke', '#475569').attr('stroke-dasharray', '2,4');
  g.append('text').attr('x', X(ARMOR.maxStake) - 4).attr('y', 10).attr('fill', '#64748B').attr('font-size', 10).attr('text-anchor', 'end').text('máx. antes de la partida');

  const marker = g.append('g').attr('class', 'marker');
  marker.append('line').attr('y1', 0).attr('y2', INNER_H).attr('stroke', '#14F195').attr('stroke-dasharray', '3,3');
  marker.append('circle').attr('class', 'dot').attr('r', 7).attr('fill', '#EAB308').attr('stroke', '#090B0E').attr('stroke-width', 2);
}

/** Durabilidad según lo apostado, con la curva real del juego y una línea recta de comparación. */
export default function D3ArmorCurve({ stake }) {
  const svgRef = useRef(null);

  useEffect(() => {
    const el = svgRef.current;
    drawStatic(el);
    return () => d3.select(el).selectAll('*').remove();
  }, []);

  useEffect(() => {
    const marker = d3.select(svgRef.current).select('.marker');
    const px = X(stake);
    marker.select('line').attr('x1', px).attr('x2', px);
    marker.select('.dot').attr('cx', px).attr('cy', Y(armorDurability(Math.round(stake * USDC))));
  }, [stake]);

  return <svg ref={svgRef} className="w-full h-auto" role="img" aria-label="Durabilidad de la armadura según el USDC apostado" />;
}
