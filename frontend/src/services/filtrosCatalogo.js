export function filtrarProductos(productos, filtros) {
  const { query = '', categoria = 'Todas', genero = 'Todos', talla = 'Todas',
    color = 'Todos', precioMin = '', precioMax = '', orden = 'nombre' } = filtros
  const q = query.trim().toLocaleLowerCase('es')
  const precioDe = p => {
    const valores = (p.variantes || []).map(v => Number(v.precio)).filter(n => !Number.isNaN(n))
    return valores.length ? Math.min(...valores) : null
  }
  return productos.filter(p => {
    const variantes = p.variantes || []
    const minimo = precioMin === '' ? null : Number(precioMin)
    const maximo = precioMax === '' ? null : Number(precioMax)
    const texto = `${p.nombre || ''} ${p.categoria || ''} ${variantes.map(v => v.color).join(' ')} ${p.publicoObjetivo || ''}`.toLocaleLowerCase('es')
    return (categoria === 'Todas' || p.categoria === categoria)
      && (genero === 'Todos' || (p.publicoObjetivo || '').toUpperCase() === genero.toUpperCase())
      && (talla === 'Todas' || variantes.some(v => v.talla === talla))
      && (color === 'Todos' || variantes.some(v => v.color === color))
      && (minimo === null || (precioDe(p) !== null && precioDe(p) >= minimo))
      && (maximo === null || (precioDe(p) !== null && precioDe(p) <= maximo))
      && (!q || texto.includes(q))
  }).sort((a, b) => {
    if (orden === 'precio-asc') return (precioDe(a) ?? 1e9) - (precioDe(b) ?? 1e9)
    if (orden === 'precio-desc') return (precioDe(b) ?? -1) - (precioDe(a) ?? -1)
    return (a.nombre || '').localeCompare(b.nombre || '', 'es')
  })
}

export function paginarProductos(productos, pagina, porPagina) {
  const totalPaginas = Math.max(1, Math.ceil(productos.length / porPagina))
  const paginaActual = Math.max(1, Math.min(pagina, totalPaginas))
  const inicio = (paginaActual - 1) * porPagina
  return { totalPaginas, paginaActual, productos: productos.slice(inicio, inicio + porPagina) }
}
