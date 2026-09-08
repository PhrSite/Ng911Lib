/////////////////////////////////////////////////////////////////////////////////////
//  File:   Interior.cs                                             7 Sep 26 PHR
/////////////////////////////////////////////////////////////////////////////////////

using System.Xml;
using System.Xml.Serialization;

namespace Pidf;

/// <summary>
/// Class that implements the interior node XML schema for a Polygon. 
/// See <a href="https://www.rfc-editor.org/info/rfc5964">RFC 5964</a>.
/// </summary>
[Serializable()]
[XmlType(AnonymousType = true, Namespace = "http://www.opengis.net/gml")]
[XmlRoot(Namespace = "http://www.opengis.net/gml", IsNullable = false)]
public class Interior
{
    /// <summary>
    /// Default constructor
    /// </summary>
    public Interior()
    {
    }

    /// <summary>
    /// Gets or sets the LinearRing element. This will be either a LinearPosRing or a LinearCompact ring object.
    /// </summary>
    [XmlElement("LinearRing")]
    public LinearRing LinearRing = null;
}
