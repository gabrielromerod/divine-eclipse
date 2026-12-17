import { useEffect, useRef } from 'react';
import * as d3 from 'd3';

const WIDTH = 360;
const HEIGHT = 110;
const MARGIN = { top: 10, right: 10, bottom: 10, left: 10 };
const INNER_W = WIDTH - MARGIN.left - MARGIN.right;
const INNER_H = HEIGHT - MARGIN.top - MARGIN.bottom;

/** Línea en vivo de tu saldo durante la partida, con la entrada inicial como referencia. */
export default function D3EarningsLine({ history, totalTicks, baseline, pad = 0.5 }) {
  const svgRef = useRef(null);

  useEffect(() => {
    const svg = d3.select(svgRef.current).attr('viewBox', `0 0 ${WIDTH} ${HEIGHT}`);
    const [minV, maxV] = d3.extent([...history, baseline]);
    const x = d3.scaleLinear().domain([0, totalTicks]).range([0, INNER_W]);
    const y = d3.scaleLinear().domain([Math.max(0, minV - pad), maxV + pad]).range([INNER_H, 0]);
    const above = history[history.length - 1] >= baseline;
    const color = above ? '#14F195' : '#EF4444';

    const root = svg
      .selectAll('g.root')
      .data([null])
      .join('g')
      .attr('class', 'root')
      .attr('transform', `translate(${MARGIN.left},${MARGIN.top})`);

    root
      .selectAll('line.baseline')
      .data([baseline])
      .join('line')
      .attr('class', 'baseline')
      .attr('x1', 0)
      .attr('x2', INNER_W)
      .attr('y1', (d) => y(d))
      .attr('y2', (d) => y(d))
      .attr('stroke', '#94A3B8')
      .attr('stroke-opacity', 0.5)
      .attr('stroke-dasharray', '4,4');

    root
      .selectAll('path.area')
      .data([history])
      .join('path')
      .attr('class', 'area')
      .attr('fill', color)
      .attr('fill-opacity', 0.12)
      .attr('d', d3.area().x((_, i) => x(i)).y0(INNER_H).y1((d) => y(d)).curve(d3.curveMonotoneX));

    root
      .selectAll('path.line')
      .data([history])
      .join('path')
      .attr('class', 'line')
      .attr('fill', 'none')
      .attr('stroke', color)
      .attr('stroke-width', 2.5)
      .attr('d', d3.line().x((_, i) => x(i)).y((d) => y(d)).curve(d3.curveMonotoneX));

    root
      .selectAll('circle.head')
      .data([history[history.length - 1]])
      .join('circle')
      .attr('class', 'head')
      .attr('r', 4)
      .attr('fill', color)
      .attr('cx', x(history.length - 1))
      .attr('cy', (d) => y(d));
  }, [history, totalTicks, baseline, pad]);

  return <svg ref={svgRef} className="w-full h-auto" role="img" aria-label="Evolución de tus ganancias durante la partida" />;
}
